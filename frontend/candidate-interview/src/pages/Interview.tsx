import { useEffect, useState, useRef } from 'react';
import { useNavigate } from 'react-router-dom';
import InterviewChat from '../components/InterviewChat';
import VideoRecorder from '../components/VideoRecorder';
import './Interview.css';

const Interview = () => {
  const navigate = useNavigate();
  const [sessionId, setSessionId] = useState<number | null>(null);
  const [jobTitle, setJobTitle] = useState('');
  const [interviewEnded, setInterviewEnded] = useState(false);
  const videoRecorderRef = useRef<{ stopAndUpload: () => Promise<void> } | null>(null);

  useEffect(() => {
    const storedSessionId = localStorage.getItem('sessionId');
    const storedJobTitle = localStorage.getItem('jobTitle');

    if (!storedSessionId) {
      navigate('/');
      return;
    }

    setSessionId(parseInt(storedSessionId));
    setJobTitle(storedJobTitle || 'Interview');
  }, [navigate]);

  const handleEndInterview = async () => {
    setInterviewEnded(true);
    // Stop and upload video before ending
    if (videoRecorderRef.current) {
      try {
        await videoRecorderRef.current.stopAndUpload();
      } catch (error) {
        console.error('Error uploading video:', error);
      }
    }
    setTimeout(() => {
      alert('Interview completed! Thank you for your time.');
      localStorage.removeItem('sessionId');
      localStorage.removeItem('jobId');
      localStorage.removeItem('jobTitle');
      navigate('/');
    }, 2000);
  };

  if (!sessionId) {
    return <div className="loading">Loading...</div>;
  }

  return (
    <div className="interview-page">
      <header className="interview-header">
        <h1>{jobTitle} - Interview</h1>
        {interviewEnded && <div className="ended-badge">Interview Ended</div>}
      </header>

      <div className="interview-content">
        <div className="video-section">
          <VideoRecorder ref={videoRecorderRef} sessionId={sessionId} />
        </div>
        <div className="chat-section">
          <InterviewChat sessionId={sessionId} onEndInterview={handleEndInterview} />
        </div>
      </div>
    </div>
  );
};

export default Interview;

