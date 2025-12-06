import { useEffect, useRef, useState, forwardRef, useImperativeHandle } from 'react';
import { interviewService } from '../services/interviewService';
import './VideoRecorder.css';

interface VideoRecorderProps {
  sessionId: number;
}

export interface VideoRecorderHandle {
  stopAndUpload: () => Promise<void>;
}

const VideoRecorder = forwardRef<VideoRecorderHandle, VideoRecorderProps>(({ sessionId }, ref) => {
  const videoRef = useRef<HTMLVideoElement>(null);
  const mediaRecorderRef = useRef<MediaRecorder | null>(null);
  const chunksRef = useRef<Blob[]>([]);
  const [isRecording, setIsRecording] = useState(false);
  const [recordingStatus, setRecordingStatus] = useState('Not Started');

  useEffect(() => {
    startCamera();
    return () => {
      stopCamera();
    };
  }, []);

  const startCamera = async () => {
    try {
      const stream = await navigator.mediaDevices.getUserMedia({
        video: true,
        audio: true,
      });

      if (videoRef.current) {
        videoRef.current.srcObject = stream;
      }

      // Start recording automatically
      startRecording(stream);
    } catch (error) {
      console.error('Error accessing camera:', error);
      setRecordingStatus('Camera access denied');
    }
  };

  const startRecording = (stream: MediaStream) => {
    try {
      // Try different MIME types in order of preference
      const options = [
        { mimeType: 'video/webm;codecs=vp9,opus' },
        { mimeType: 'video/webm;codecs=vp8,opus' },
        { mimeType: 'video/webm' },
        { mimeType: 'video/mp4' },
      ];

      let mediaRecorder: MediaRecorder | null = null;
      for (const option of options) {
        if (MediaRecorder.isTypeSupported(option.mimeType)) {
          try {
            mediaRecorder = new MediaRecorder(stream, option);
            break;
          } catch (e) {
            continue;
          }
        }
      }

      if (!mediaRecorder) {
        // Fallback to default
        mediaRecorder = new MediaRecorder(stream);
      }

      mediaRecorder.ondataavailable = (event) => {
        if (event.data.size > 0) {
          chunksRef.current.push(event.data);
        }
      };

      mediaRecorder.onstop = async () => {
        if (chunksRef.current.length > 0) {
          const blob = new Blob(chunksRef.current, { type: 'video/webm' });
          await uploadVideo(blob);
          chunksRef.current = [];
        }
      };

      mediaRecorder.onerror = (event) => {
        console.error('MediaRecorder error:', event);
        setRecordingStatus('Recording error');
      };

      mediaRecorderRef.current = mediaRecorder;
      mediaRecorder.start(5000); // Collect data every 5 seconds
      setIsRecording(true);
      setRecordingStatus('Recording...');
    } catch (error) {
      console.error('Error starting recording:', error);
      setRecordingStatus('Recording failed - check browser support');
    }
  };

  const uploadVideo = async (blob: Blob) => {
    try {
      const file = new File([blob], `session_${sessionId}.webm`, {
        type: 'video/webm',
      });
      await interviewService.uploadVideo(sessionId, file);
      setRecordingStatus('Video uploaded');
    } catch (error) {
      console.error('Error uploading video:', error);
      setRecordingStatus('Upload failed');
    }
  };

  const stopAndUpload = async () => {
    // Stop recording first and upload
    if (mediaRecorderRef.current && isRecording) {
      mediaRecorderRef.current.stop();
      setIsRecording(false);
      setRecordingStatus('Uploading...');
      // Wait a bit for the onstop event to fire and upload
      await new Promise(resolve => setTimeout(resolve, 2000));
    }
  };

  useImperativeHandle(ref, () => ({
    stopAndUpload
  }));

  const stopCamera = async () => {
    await stopAndUpload();
    
    if (videoRef.current?.srcObject) {
      const stream = videoRef.current.srcObject as MediaStream;
      stream.getTracks().forEach((track) => track.stop());
    }
  };

  return (
    <div className="video-recorder">
      <div className="video-container">
        <video ref={videoRef} autoPlay muted playsInline />
        <div className="recording-indicator">
          <span className={`status-dot ${isRecording ? 'recording' : ''}`}></span>
          <span>{recordingStatus}</span>
        </div>
      </div>
    </div>
  );
});

VideoRecorder.displayName = 'VideoRecorder';

export default VideoRecorder;

