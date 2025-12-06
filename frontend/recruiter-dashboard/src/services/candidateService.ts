import api from './api';

export interface Metric {
  interest: number;
  talent: number;
  previousHistory: number;
  jobFit: number;
  hrFit: number;
  notes?: string;
}

export interface ConversationItem {
  role: string;
  content: string;
  timestamp: string;
}

export interface InterviewSession {
  id: number;
  jobId: number;
  jobTitle: string;
  status: string;
  startedAt: string;
  endedAt?: string;
  metrics?: Metric;
  hasVideo: boolean;
  conversations?: ConversationItem[];
}

export interface Candidate {
  id: number;
  jobCredentialId: number;
  name?: string;
  email?: string;
  startedAt?: string;
  completedAt?: string;
  interviewSessions: InterviewSession[];
}

export const candidateService = {
  getCandidate: async (candidateId: number): Promise<Candidate> => {
    const response = await api.get<Candidate>(`/candidates/${candidateId}`);
    return response.data;
  },

  getCandidatesByJob: async (jobId: number): Promise<any[]> => {
    const response = await api.get<any[]>(`/candidates/job/${jobId}`);
    return response.data;
  },
};

