export interface ICustomer {
  customerId: number;
  firstName: string;
  lastName: string;
  fullName?: string;
  email: string;
  emailId?: string;
  gender?: string;
  contactno: number;
  phoneNumber?: string;
  address?: string;
  cusaddress?: string;
  dob?: string;
  dateOfBirth?: string;
  role?: string;
  isActive?: boolean;
  createdAt?: string;
  updatedAt?: string;
}

export interface ILoginRequest {
  email: string;
  password: string;
}

export interface IRegisterRequest {
  firstName: string;
  lastName: string;
  email: string;
  password: string;
  phoneNumber?: string;
  contactno?: number;
  gender?: string;
  address?: string;
  dateOfBirth?: string;
}

export interface ICustomerUpdateRequest {
  firstName: string;
  lastName: string;
  gender?: string;
  contactno?: number;
  phoneNumber?: string;
  address?: string;
  dob?: string;
  dateOfBirth?: string;
}

export interface IAuthResponse {
  authenticated: boolean;
  customerId?: number | null;
  firstName: string;
  lastName: string;
  fullName: string;
  email: string;
  role: string;
  tokenType: string;
  token: string;
  expiresAt: string;
  profile?: ICustomer | null;
}

export interface IAuthSession {
  token: string;
  expiresAt: string;
  role: 'Customer' | 'Admin' | string;
  email: string;
  displayName: string;
  customerId?: number | null;
  profile?: ICustomer | null;
}

export interface IAdminAuthResponse extends IAuthResponse { }
