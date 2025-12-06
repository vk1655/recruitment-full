import { useState, useEffect, useRef } from 'react';
import { interviewService, type ConversationItem } from '../services/interviewService';
import './InterviewChat.css';

interface InterviewChatProps {
  sessionId: number;
  onEndInterview: () => void;
}

const InterviewChat = ({ sessionId, onEndInterview }: InterviewChatProps) => {
  const [messages, setMessages] = useState<ConversationItem[]>([]);
  const [inputMessage, setInputMessage] = useState('');
  const [loading, setLoading] = useState(false);
  const [interviewEnded, setInterviewEnded] = useState(false);
  const messagesEndRef = useRef<HTMLDivElement>(null);

  useEffect(() => {
    scrollToBottom();
  }, [messages]);

  const scrollToBottom = () => {
    messagesEndRef.current?.scrollIntoView({ behavior: 'smooth' });
  };

  const sendMessage = async (e: React.FormEvent) => {
    e.preventDefault();
    if (!inputMessage.trim() || loading || interviewEnded) return;

    const userMessageText = inputMessage;
    const userMessage: ConversationItem = {
      role: 'User',
      content: userMessageText,
      timestamp: new Date().toISOString(),
    };

    setMessages((prev) => [...prev, userMessage]);
    setInputMessage('');
    setLoading(true);

    try {
      const response = await interviewService.sendMessage(sessionId, userMessageText);
      const aiMessage: ConversationItem = {
        role: 'Assistant',
        content: response.message,
        timestamp: new Date().toISOString(),
      };
      setMessages((prev) => [...prev, aiMessage]);
      
      // Check if interview should end automatically
      if (response.shouldEndInterview) {
        setInterviewEnded(true);
        // Wait a moment for the message to display, then end interview
        setTimeout(() => {
          onEndInterview();
        }, 3000);
      }
    } catch (error) {
      console.error('Failed to send message:', error);
      alert('Failed to send message. Please try again.');
    } finally {
      setLoading(false);
    }
  };

  return (
    <div className="interview-chat">
      <div className="chat-header">
        <h2>Interview Chat</h2>
        {interviewEnded && (
          <div className="ended-badge">Interview Ended</div>
        )}
      </div>

      <div className="messages-container">
        {messages.length === 0 && (
          <div className="welcome-message">
            <p>Welcome to your interview! Start by introducing yourself.</p>
          </div>
        )}
        {messages.map((msg, index) => (
          <div
            key={index}
            className={`message ${msg.role === 'User' ? 'user-message' : 'ai-message'}`}
          >
            <div className="message-content">
              <div className="message-role">{msg.role === 'User' ? 'You' : 'AI Interviewer'}</div>
              <div className="message-text">{msg.content}</div>
            </div>
          </div>
        ))}
        {loading && (
          <div className="message ai-message">
            <div className="message-content">
              <div className="message-role">AI Interviewer</div>
              <div className="message-text typing">Typing...</div>
            </div>
          </div>
        )}
        <div ref={messagesEndRef} />
      </div>

      <form onSubmit={sendMessage} className="chat-input">
        <input
          type="text"
          value={inputMessage}
          onChange={(e) => setInputMessage(e.target.value)}
          placeholder={interviewEnded ? 'Interview has ended' : 'Type your message...'}
          disabled={loading || interviewEnded}
        />
        <button type="submit" disabled={loading || interviewEnded || !inputMessage.trim()}>
          Send
        </button>
      </form>
    </div>
  );
};

export default InterviewChat;

