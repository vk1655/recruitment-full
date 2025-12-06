import { useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { useNotification } from '../hooks/useNotification';
import { jobService, type Job } from '../services/jobService';
import './Dashboard.css';

const Dashboard = () => {
  const { showNotification } = useNotification();
  const [jobs, setJobs] = useState<Job[]>([]);
  const [loading, setLoading] = useState(true);
  const [showCreateModal, setShowCreateModal] = useState(false);
  const [newJobTitle, setNewJobTitle] = useState('');
  const [newJobSpec, setNewJobSpec] = useState('');
  const navigate = useNavigate();

  useEffect(() => {
    loadJobs();
  }, []);

  const loadJobs = async () => {
    try {
      const data = await jobService.getJobs();
      setJobs(data);
    } catch (error) {
      console.error('Failed to load jobs:', error);
    } finally {
      setLoading(false);
    }
  };

  const handleCreateJob = async (e: React.FormEvent) => {
    e.preventDefault();
    try {
      await jobService.createJob({
        title: newJobTitle,
        jobSpec: newJobSpec,
      });
      setNewJobTitle('');
      setNewJobSpec('');
      setShowCreateModal(false);
      loadJobs();
      showNotification('Job created successfully', 'success');
    } catch (error) {
      console.error('Failed to create job:', error);
      showNotification('Failed to create job', 'error');
    }
  };

  const handleLogout = () => {
    localStorage.removeItem('token');
    localStorage.removeItem('userId');
    localStorage.removeItem('email');
    navigate('/login');
  };

  if (loading) {
    return <div className="loading">Loading...</div>;
  }

  return (
    <div className="dashboard">
      <header className="dashboard-header">
        <h1>Recruitment Dashboard</h1>
        <div className="header-actions">
          <span>Welcome, {localStorage.getItem('email')}</span>
          <button onClick={handleLogout}>Logout</button>
        </div>
      </header>

      <div className="dashboard-content">
        <div className="jobs-header">
          <h2>Jobs</h2>
          <button onClick={() => setShowCreateModal(true)} className="btn-primary">
            Create Job
          </button>
        </div>

        <div className="jobs-grid">
          {jobs.map((job) => (
            <div
              key={job.id}
              className="job-card"
              onClick={() => navigate(`/jobs/${job.id}`)}
            >
              <h3>{job.title}</h3>
              <p className="job-id">ID: {job.id}</p>
              <p className="job-date">
                Created: {new Date(job.createdAt).toLocaleDateString()}
              </p>
            </div>
          ))}
          {jobs.length === 0 && (
            <p className="no-jobs">No jobs yet. Create your first job!</p>
          )}
        </div>
      </div>

      {showCreateModal && (
        <div className="modal-overlay" onClick={() => setShowCreateModal(false)}>
          <div className="modal-content" onClick={(e) => e.stopPropagation()}>
            <h2>Create New Job</h2>
            <form onSubmit={handleCreateJob}>
              <div className="form-group">
                <label>Job Title</label>
                <input
                  type="text"
                  value={newJobTitle}
                  onChange={(e) => setNewJobTitle(e.target.value)}
                  placeholder="e.g., .NET Developer"
                  required
                />
              </div>
              <div className="form-group">
                <label>Job Specification</label>
                <textarea
                  value={newJobSpec}
                  onChange={(e) => setNewJobSpec(e.target.value)}
                  placeholder="Enter job description, requirements, etc."
                  rows={10}
                  required
                />
              </div>
              <div className="modal-actions">
                <button type="button" onClick={() => setShowCreateModal(false)}>
                  Cancel
                </button>
                <button type="submit" className="btn-primary">
                  Create
                </button>
              </div>
            </form>
          </div>
        </div>
      )}
    </div>
  );
};

export default Dashboard;

