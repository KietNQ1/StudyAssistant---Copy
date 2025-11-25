import { TopicResponseDto, CourseResponseDto } from '../types/topic';

/**
 * Mock data for testing Topic components
 * Use this when Backend is not available
 */

export const mockCourse: CourseResponseDto = {
  id: 1,
  title: "Essential Skills for Data Analysis",
  description: "Comprehensive course covering data structures, algorithms, and analysis techniques"
};

export const mockTopics: TopicResponseDto[] = [
  {
    id: 1,
    courseId: 1,
    parentTopicId: null,
    title: "01. Foundations of IT & Mathematics",
    description: "Mathematical foundations and IT basics",
    content: null,
    orderIndex: 1,
    estimatedTimeMinutes: 120,
    isCompleted: true,
    courseName: "Essential Skills for Data Analysis",
    parentTopicTitle: null
  },
  {
    id: 2,
    courseId: 1,
    parentTopicId: null,
    title: "Chapter 01: Basic Data Structures",
    description: "Introduction to fundamental data structures",
    content: `<h1>Basic Data Structures</h1>
<p>Cấu trúc dữ liệu cơ bản</p>
<h2>1. Array (Mảng)</h2>
<ul>
<li>Lưu trữ nhiều phần tử cùng kiểu dữ liệu trong các vị trí liền tiếp nhau.</li>
<li>Truy cập nhanh bằng chỉ số.</li>
<li>Kích thước cố định, khó chèn/xóa giữa mảng.</li>
</ul>
<h2>2. Linked List (Danh sách liên kết)</h2>
<ul>
<li>Gồm các node, mỗi node chứa dữ liệu và con trỏ đến node kế tiếp.</li>
<li>Dễ chèn hoặc xóa phần tử.</li>
<li>Truy cập chậm vì phải duyệt tuần tự.</li>
</ul>
<h2>3. Stack (Ngăn xếp)</h2>
<ul>
<li>Hoạt động theo nguyên tắc LIFO (Last In, First Out).</li>
<li>Dùng cho việc quay lui, undo/redo, và xử lý biểu thức.</li>
</ul>`,
    orderIndex: 2,
    estimatedTimeMinutes: 90,
    isCompleted: false,
    courseName: "Essential Skills for Data Analysis",
    parentTopicTitle: null
  },
  {
    id: 3,
    courseId: 1,
    parentTopicId: null,
    title: "Chapter 02: Mathematics of Probability and Statistics",
    description: "Statistical foundations for data analysis",
    content: null,
    orderIndex: 3,
    estimatedTimeMinutes: 150,
    isCompleted: false,
    courseName: "Essential Skills for Data Analysis",
    parentTopicTitle: null
  },
  {
    id: 4,
    courseId: 1,
    parentTopicId: null,
    title: "Chapter 03: Introduction to Data Concepts",
    description: "Core data analysis concepts",
    content: null,
    orderIndex: 4,
    estimatedTimeMinutes: 80,
    isCompleted: false,
    courseName: "Essential Skills for Data Analysis",
    parentTopicTitle: null
  },
  {
    id: 5,
    courseId: 1,
    parentTopicId: null,
    title: "Working with Data (SQL & Excel)",
    description: "Practical data manipulation tools",
    content: null,
    orderIndex: 5,
    estimatedTimeMinutes: 200,
    isCompleted: false,
    courseName: "Essential Skills for Data Analysis",
    parentTopicTitle: null
  },
  {
    id: 6,
    courseId: 1,
    parentTopicId: null,
    title: "Data Analysis Programming",
    description: "Programming for data analysis",
    content: null,
    orderIndex: 6,
    estimatedTimeMinutes: 180,
    isCompleted: false,
    courseName: "Essential Skills for Data Analysis",
    parentTopicTitle: null
  },
  {
    id: 7,
    courseId: 1,
    parentTopicId: null,
    title: "Data Visualization & Dashboards",
    description: "Creating effective data visualizations",
    content: null,
    orderIndex: 7,
    estimatedTimeMinutes: 160,
    isCompleted: false,
    courseName: "Essential Skills for Data Analysis",
    parentTopicTitle: null
  },
  {
    id: 8,
    courseId: 1,
    parentTopicId: null,
    title: "Statistical Analysis & Forecasting",
    description: "Advanced statistical techniques",
    content: null,
    orderIndex: 8,
    estimatedTimeMinutes: 220,
    isCompleted: false,
    courseName: "Essential Skills for Data Analysis",
    parentTopicTitle: null
  },
  {
    id: 9,
    courseId: 1,
    parentTopicId: null,
    title: "Capstone Project & Portfolio",
    description: "Final project showcasing skills",
    content: null,
    orderIndex: 9,
    estimatedTimeMinutes: 300,
    isCompleted: false,
    courseName: "Essential Skills for Data Analysis",
    parentTopicTitle: null
  }
];

/**
 * Mock API service for testing without backend
 */
export const mockTopicApi = {
  getCourses: async (): Promise<CourseResponseDto[]> => {
    // Simulate API delay
    await new Promise(resolve => setTimeout(resolve, 1000));
    return [mockCourse];
  },

  getTopicsByCourse: async (courseId: number): Promise<TopicResponseDto[]> => {
    await new Promise(resolve => setTimeout(resolve, 800));
    return mockTopics.filter(topic => topic.courseId === courseId);
  },

  getTopicById: async (topicId: number): Promise<TopicResponseDto> => {
    await new Promise(resolve => setTimeout(resolve, 500));
    const topic = mockTopics.find(t => t.id === topicId);
    if (!topic) throw new Error('Topic not found');
    return topic;
  },

  markTopicCompleted: async (topicId: number): Promise<void> => {
    await new Promise(resolve => setTimeout(resolve, 300));
    const topic = mockTopics.find(t => t.id === topicId);
    if (topic) {
      topic.isCompleted = true;
    }
  }
};

export default {
  mockCourse,
  mockTopics,
  mockTopicApi
};