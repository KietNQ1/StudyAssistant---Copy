import httpClient from "./httpClient";
import { CourseCardDto } from "../types/course";
import { CreateCourseDto, HistoryCourseDto } from "../types/course";

const courseApi = {

    // POST: tạo course
    create: async (data: CreateCourseDto): Promise<HistoryCourseDto> => {
        const res = await httpClient.post<HistoryCourseDto>("/Courses", data);
        return res.data;
    },

    // GET: lấy danh sách course của user (History) – dùng sau này
    getCourses: async (): Promise<HistoryCourseDto[]> => {
        const res = await httpClient.get<HistoryCourseDto[]>("/Courses");
        return res.data;
    },

  async getMyCourses(): Promise<CourseCardDto[]> {
    const res = await httpClient.get("/courses/my");
    // BE đã trả đúng shape CourseDto nên return thẳng
    return res.data as CourseCardDto[];
  },
};
 export default courseApi;