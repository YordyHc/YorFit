export interface Member {
  id: number;
  name: string;
  username: string;
  email: string;
  phone: string;
  website: string;
  company: {
    name: string;
    catchPhrase: string;
    bs: string;
  };
}

export interface CreateMemberDto {
  name: string;
  email: string;
}

export interface UpdateMemberDto {
  name?: string;
  email?: string;
}
