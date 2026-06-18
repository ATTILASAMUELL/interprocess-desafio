export enum Gender {
  Male = 1,
  Female = 2,
  Other = 3
}

export enum StatusType {
  Active = 1,
  Inactive = 2
}

export interface Patient {
  id: string;
  fullName: string;
  birthDate: string;
  cpf: string;
  gender: Gender;
  zipCode: string | null;
  city: string | null;
  district: string | null;
  street: string | null;
  complement: string | null;
  status: StatusType;
  createdAt: string;
  updatedAt: string;
}

export interface CreatePatientRequest {
  fullName: string;
  birthDate: string;
  cpf: string;
  gender: Gender;
  zipCode: string | null;
  city: string | null;
  district: string | null;
  street: string | null;
  complement: string | null;
  status: StatusType;
}

export type UpdatePatientRequest = CreatePatientRequest;

export interface PatientFilter {
  fullName?: string;
  cpf?: string;
  status?: StatusType;
}
