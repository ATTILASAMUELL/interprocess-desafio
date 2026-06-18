import { StatusType } from './patient.model';

export interface Attendance {
  id: string;
  patientId: string;
  patientName: string;
  attendanceDate: string;
  description: string;
  status: StatusType;
  createdAt: string;
  updatedAt: string;
}

export interface CreateAttendanceRequest {
  patientId: string;
  attendanceDate: string;
  description: string;
  status: StatusType;
}

export type UpdateAttendanceRequest = CreateAttendanceRequest;

export interface AttendanceFilter {
  patientId?: string;
  status?: StatusType;
  startDate?: string;
  endDate?: string;
}
