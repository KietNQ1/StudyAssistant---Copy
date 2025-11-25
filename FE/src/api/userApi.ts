import httpClient from "./httpClient";
import { UserResponseDto, UserCreateDto, UserUpdateDto } from "../types/user";

const userApi = {
    
    getAll: async (): Promise<UserResponseDto[]> => {
        const res = await httpClient.get<UserResponseDto[]>("/User");
        return res.data;
    },

    
    getById: async (id: number): Promise<UserResponseDto> => {
        const res = await httpClient.get<UserResponseDto>(`/User/${id}`);
        return res.data;
    },

    
    create: async (data: UserCreateDto): Promise<UserResponseDto> => {
        const res = await httpClient.post<UserResponseDto>("/User", data);
        return res.data;
    },

  
    update: async (id: number, data: UserUpdateDto): Promise<void> => {
        await httpClient.put(`/User/${id}`, data);
    },

    
    remove: async (id: number): Promise<void> => {
        await httpClient.delete(`/User/${id}`);
    },
};

export default userApi;
