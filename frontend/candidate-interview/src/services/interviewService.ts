import api from './api';

export interface CandidateLoginRequest {
  username: string;
  password: string;
}

export interface StartInterviewRequest {
  jobCredentialId: number;
  name?: string;
  email?: string;
}

export interface StartInterviewResponse {
  sessionId: number;
  jobId: number;
  jobTitle: string;
}

export interface ConversationRequest {
  message: string;
}

export interface ConversationResponse {
  message: string;
  role: string;
  shouldEndInterview?: boolean;
}

export interface ConversationItem {
  role: string;
  content: string;
  timestamp: string;
}

export const interviewService = {
  login: async (data: CandidateLoginRequest): Promise<{ success: boolean; jobCredentialId: number; jobId: number }> => {
    const response = await api.post('/auth/candidate', data);
    return response.data;
  },

  startInterview: async (data: StartInterviewRequest): Promise<StartInterviewResponse> => {
    const response = await api.post<StartInterviewResponse>('/interviews/start', data);
    return response.data;
  },

  sendMessage: async (sessionId: number, message: string): Promise<ConversationResponse> => {
    const response = await api.post<ConversationResponse>(`/interviews/${sessionId}/conversation`, { message });
    return response.data;
  },

  endInterview: async (sessionId: number): Promise<void> => {
    await api.post(`/interviews/${sessionId}/end`);
  },

  uploadVideo: async (sessionId: number, file: File): Promise<void> => {
    const formData = new FormData();
    formData.append('file', file);
    await api.post(`/interviews/${sessionId}/video/upload`, formData, {
      headers: {
        'Content-Type': 'multipart/form-data',
      },
    });
  },
};

