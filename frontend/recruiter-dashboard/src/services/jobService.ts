import api from './api';

export interface Job {
  id: number;
  title: string;
  jobSpec: string;
  userId: number;
  createdAt: string;
}

export interface CreateJobRequest {
  title: string;
  jobSpec: string;
}

export interface Credential {
  id: number;
  jobId: number;
  username: string;
  password: string;
  isUsed: boolean;
  createdAt: string;
}

export const jobService = {
  getJobs: async (): Promise<Job[]> => {
    const response = await api.get<Job[]>('/jobs');
    return response.data;
  },

  getJob: async (id: number): Promise<Job> => {
    const response = await api.get<Job>(`/jobs/${id}`);
    return response.data;
  },

  createJob: async (data: CreateJobRequest): Promise<Job> => {
    const response = await api.post<Job>('/jobs', data);
    return response.data;
  },

  deleteJob: async (id: number): Promise<void> => {
    await api.delete(`/jobs/${id}`);
  },

  generateCredential: async (jobId: number): Promise<Credential> => {
    const response = await api.post<Credential>(`/jobs/${jobId}/credentials`);
    return response.data;
  },

  getCredentials: async (jobId: number): Promise<Credential[]> => {
    const response = await api.get<Credential[]>(`/jobs/${jobId}/credentials`);
    return response.data;
  },
};

