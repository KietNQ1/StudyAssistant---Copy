export interface UserResponseDto {
    id: number;
    fullName: string;
    email: string;
    createdAt: string;
    updatedAt: string;
    
}
export interface UserCreateDto {
    fullName: string;
    email: string;
    password: string;
}
export interface UserUpdateDto {
    id: number;
    fullName: string;
    email: string;
}