import { useEffect, useState, useRef } from 'react';
import { useParams, useNavigate } from 'react-router-dom';
import { useNotification } from '../hooks/useNotification';
import { jobService, type Job, type Credential } from '../services/jobService';
import { candidateService, type Candidate } from '../services/candidateService';
import './JobDetails.css';

const JobDetails = () => {
  const { id } = useParams<{ id: string }>();
  const navigate = useNavigate();
  const { showNotification } = useNotification();
  const [job, setJob] = useState<Job | null>(null);
  const [credentials, setCredentials] = useState<Credential[]>([]);
  const [candidates, setCandidates] = useState<any[]>([]);
  const [loading, setLoading] = useState(true);
  const [selectedCandidate, setSelectedCandidate] = useState<Candidate | null>(null);
  const pollingIntervalRef = useRef<number | null>(null);

  useEffect(() => {
    if (id) {
      loadJobDetails();
      loadCredentials();
      loadCandidates();
    }

    // Poll for metrics updates every 5 seconds if there are completed interviews without metrics
    pollingIntervalRef.current = window.setInterval(() => {
      if (id) {
        loadCandidates();
      }
    }, 5000);

    return () => {
      if (pollingIntervalRef.current) {
        clearInterval(pollingIntervalRef.current);
      }
    };
  }, [id]);

  const loadJobDetails = async () => {
    try {
      const data = await jobService.getJob(parseInt(id!));
      setJob(data);
    } catch (error) {
      console.error('Failed to load job:', error);
    } finally {
      setLoading(false);
    }
  };

  const loadCredentials = async () => {
    try {
      const data = await jobService.getCredentials(parseInt(id!));
      setCredentials(data);
    } catch (error) {
      console.error('Failed to load credentials:', error);
    }
  };

  const loadCandidates = async () => {
    try {
      const data = await candidateService.getCandidatesByJob(parseInt(id!));
      setCandidates(data);
    } catch (error) {
      console.error('Failed to load candidates:', error);
    }
  };

  const handleGenerateCredential = async () => {
    try {
      await jobService.generateCredential(parseInt(id!));
      loadCredentials();
      showNotification('Credential generated successfully', 'success');
    } catch (error) {
      console.error('Failed to generate credential:', error);
      showNotification('Failed to generate credential', 'error');
    }
  };

  const handleViewCandidate = async (candidateId: number) => {
    try {
      const data = await candidateService.getCandidate(candidateId);
      setSelectedCandidate(data);
      
      // Check if metrics are available
      const hasMetrics = data.interviewSessions.some(s => s.metrics);
      if (!hasMetrics && data.interviewSessions.some(s => s.endedAt)) {
        // Start polling for this specific candidate
        let pollCount = 0;
        const maxPolls = 20; // Poll for max 20 times (20 * 3 = 60 seconds)
        const pollForMetrics = window.setInterval(async () => {
          pollCount++;
          try {
            const updatedData = await candidateService.getCandidate(candidateId);
            setSelectedCandidate(updatedData);
            
            const nowHasMetrics = updatedData.interviewSessions.some(s => s.metrics);
            if (nowHasMetrics) {
              clearInterval(pollForMetrics);
              showNotification('Metrics have been generated', 'success');
            } else if (pollCount >= maxPolls) {
              clearInterval(pollForMetrics);
              showNotification('Metrics are taking longer than expected', 'warning');
            }
          } catch (error) {
            console.error('Error polling for metrics:', error);
            if (pollCount >= maxPolls) {
              clearInterval(pollForMetrics);
            }
          }
        }, 3000);
      }
    } catch (error) {
      console.error('Failed to load candidate:', error);
      showNotification('Failed to load candidate details', 'error');
    }
  };

  const copyToClipboard = (text: string) => {
    navigator.clipboard.writeText(text);
    showNotification('Copied to clipboard!', 'success', 2000);
  };

  if (loading) {
    return <div className="loading">Loading...</div>;
  }

  if (!job) {
    return <div className="error">Job not found</div>;
  }

  return (
    <div className="job-details">
      <header className="details-header">
        <button onClick={() => navigate('/dashboard')} className="back-button">
          ← Back
        </button>
        <h1>{job.title}</h1>
      </header>

      <div className="details-content">
        <div className="section">
          <h2>Job Specification</h2>
          <div className="job-spec">{job.jobSpec}</div>
        </div>

        <div className="section">
          <div className="section-header">
            <h2>Credentials</h2>
            <button onClick={handleGenerateCredential} className="btn-primary">
              Generate Credential
            </button>
          </div>
          <div className="credentials-list">
            {credentials.map((cred) => (
              <div key={cred.id} className="credential-card">
                <div className="credential-info">
                  <div>
                    <strong>Username:</strong> {cred.username}
                    <button
                      onClick={() => copyToClipboard(cred.username)}
                      className="copy-btn"
                    >
                      Copy
                    </button>
                  </div>
                  <div>
                    <strong>Password:</strong> {cred.password}
                    <button
                      onClick={() => copyToClipboard(cred.password)}
                      className="copy-btn"
                    >
                      Copy
                    </button>
                  </div>
                  <div className="credential-status">
                    Status: {cred.isUsed ? 'Used' : 'Available'}
                  </div>
                </div>
              </div>
            ))}
            {credentials.length === 0 && (
              <p className="no-data">No credentials generated yet</p>
            )}
          </div>
        </div>

        <div className="section">
          <h2>Candidates</h2>
          <div className="candidates-list">
            {candidates.map((candidate) => (
              <div
                key={candidate.id}
                className="candidate-card"
                onClick={() => handleViewCandidate(candidate.id)}
              >
                <h3>{candidate.name || 'Anonymous'}</h3>
                <p>Email: {candidate.email || 'N/A'}</p>
                <p>
                  Started: {candidate.startedAt ? new Date(candidate.startedAt).toLocaleString() : 'N/A'}
                </p>
                {candidate.interviewSessions && candidate.interviewSessions.length > 0 && (
                  <div className="session-info">
                    <p>
                      Sessions: {candidate.interviewSessions.length}
                    </p>
                    {candidate.interviewSessions[0].metrics && (
                      <div className="metrics-preview">
                        <span>Job Fit: {candidate.interviewSessions[0].metrics.jobFit}/10</span>
                        <span>HR Fit: {candidate.interviewSessions[0].metrics.hrFit}/10</span>
                      </div>
                    )}
                  </div>
                )}
              </div>
            ))}
            {candidates.length === 0 && (
              <p className="no-data">No candidates yet</p>
            )}
          </div>
        </div>
      </div>

      {selectedCandidate && (
        <div className="modal-overlay" onClick={() => setSelectedCandidate(null)}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <h2>Candidate Details</h2>
            <div className="candidate-details">
              <p><strong>Name:</strong> {selectedCandidate.name || 'N/A'}</p>
              <p><strong>Email:</strong> {selectedCandidate.email || 'N/A'}</p>
              <p><strong>Started:</strong> {selectedCandidate.startedAt ? new Date(selectedCandidate.startedAt).toLocaleString() : 'N/A'}</p>
              <p><strong>Completed:</strong> {selectedCandidate.completedAt ? new Date(selectedCandidate.completedAt).toLocaleString() : 'N/A'}</p>

              <h3>Interview Sessions</h3>
              {selectedCandidate.interviewSessions.map((session) => (
                <div key={session.id} className="session-details">
                  <h4>Session #{session.id}</h4>
                  <p>Status: {session.status}</p>
                  <p>Started: {new Date(session.startedAt).toLocaleString()}</p>
                  {session.endedAt && (
                    <p>Ended: {new Date(session.endedAt).toLocaleString()}</p>
                  )}
                  {session.metrics && (
                    <div className="metrics">
                      <h5>AI Analysis & Ratings</h5>
                      <div className="metrics-grid">
                        <div><strong>Interest:</strong> {session.metrics.interest}/10</div>
                        <div><strong>Talent:</strong> {session.metrics.talent}/10</div>
                        <div><strong>Previous History:</strong> {session.metrics.previousHistory}/10</div>
                        <div><strong>Job Fit:</strong> {session.metrics.jobFit}/10</div>
                        <div><strong>HR Fit:</strong> {session.metrics.hrFit}/10</div>
                      </div>
                      {session.metrics.notes && (
                        <div className="notes">
                          <strong>Detailed Analysis:</strong>
                          <p>{session.metrics.notes}</p>
                        </div>
                      )}
                    </div>
                  )}
                  {!session.metrics && session.endedAt && (
                    <div className="metrics">
                      <p><em>Metrics are being generated...</em></p>
                    </div>
                  )}
                  {session.conversations && session.conversations.length > 0 && (
                    <div className="transcript">
                      <h5>Interview Transcript</h5>
                      <div className="transcript-content">
                        {session.conversations.map((conv, idx) => (
                          <div key={idx} className={`transcript-message ${conv.role.toLowerCase()}`}>
                            <div className="transcript-header">
                              <strong>{conv.role === 'User' ? 'Candidate' : 'AI Interviewer'}</strong>
                              <span className="transcript-time">
                                {new Date(conv.timestamp).toLocaleString()}
                              </span>
                            </div>
                            <div className="transcript-text">{conv.content}</div>
                          </div>
                        ))}
                      </div>
                    </div>
                  )}
                  {session.hasVideo && (
                    <p>Video recording available</p>
                  )}
                </div>
              ))}
            </div>
            <button onClick={() => setSelectedCandidate(null)} className="close-btn">
              Close
            </button>
          </div>
        </div>
      )}
    </div>
  );
};

export default JobDetails;

