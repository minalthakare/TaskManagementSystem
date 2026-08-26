export interface TeamMember {
  userId: number;
  firstName: string;
  lastName: string;
  email: string;
  role: string;
}

export interface Team {
  id: number;
  name: string;
  description: string;
  managerId: number;
  managerName: string;
  createdAt: string;
  members: TeamMember[];
}