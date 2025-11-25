/**
 * Topic-related TypeScript types
 * Maps to Backend DTOs for type safety
 */

export interface CreateTopicDto {
  courseId: number;
  parentTopicId?: number | null;
  title: string;
  description?: string;
  content?: string;
  orderIndex: number;
  estimatedTimeMinutes: number;
}

export interface UpdateTopicDto {
  title: string;
  description?: string;
  content?: string;
  orderIndex: number;
  estimatedTimeMinutes: number;
  isCompleted: boolean;
}

export interface TopicResponseDto {
  id: number;
  courseId: number;
  parentTopicId?: number | null;
  title: string;
  description?: string;
  content?: string;
  orderIndex: number;
  estimatedTimeMinutes: number;
  isCompleted: boolean;
  
  // Navigation properties
  courseName?: string;
  parentTopicTitle?: string;
  childTopics?: TopicResponseDto[];
}

export interface TopicStatsDto {
  topicId: number;
  title: string;
  estimatedTimeMinutes: number;
  isCompleted: boolean;
  childTopicsCount: number;
  completedChildTopicsCount: number;
  completionPercentage: number;
  lastAccessedAt?: string | null;
  viewsCount: number;
  timeSpentMinutes: number;
}

export interface CourseTopicStatsDto {
  courseId: number;
  courseName: string;
  totalTopics: number;
  completedTopics: number;
  incompleteTopics: number;
  completionPercentage: number;
  totalEstimatedTimeMinutes: number;
  completedTimeMinutes: number;
  remainingTimeMinutes: number;
  rootTopicsCount: number;
  maxDepthLevel: number;
  lastTopicCompletedAt?: string | null;
}

export interface BulkUpdateTopicDto {
  topicId: number;
  title?: string;
  description?: string;
  orderIndex?: number;
  isCompleted?: boolean;
  estimatedTimeMinutes?: number;
}

// Course-related types (for sidebar)
export interface CourseResponseDto {
  id: number;
  title: string;
  description?: string;
  // Add other course properties as needed
}

// UI State types
export interface TopicPageState {
  selectedCourseId: number | null;
  selectedTopicId: number | null;
  topics: TopicResponseDto[];
  currentTopic: TopicResponseDto | null;
  loading: boolean;
  error: string | null;
}

// Navigation types
export interface TopicNavItem {
  id: number;
  title: string;
  parentId?: number | null;
  isCompleted: boolean;
  estimatedTime: number;
  children?: TopicNavItem[];
}