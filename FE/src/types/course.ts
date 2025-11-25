export interface CourseCardDto {
  id: number;
  title: string;
  description: string;
  thumbnailUrl: string | null;
  authorName: string;
  authorAvatarUrl: string | null;
  createdAt: string;
  subject: string;
  isPublic: boolean;
}

// DTO gửi lên khi tạo course
export interface CreateCourseDto {
    userId: number;
    title: string;
    description: string;
}

// DTO trả về cho CourseHistory
export interface HistoryCourseDto {
    id: number;
    title: string;
    description: string;
    createdAt: string;   // DateTime từ BE
    userId: number;
}
