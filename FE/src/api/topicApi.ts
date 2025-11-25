import httpClient from './httpClient';
import {
  CreateTopicDto,
  UpdateTopicDto,
  TopicResponseDto,
  TopicStatsDto,
  CourseTopicStatsDto,
  BulkUpdateTopicDto,
  CourseResponseDto
} from '../types/topic';

/**
 * Topic API Service
 * Handles all Topic-related API calls to Backend
 */
export const topicApi = {
  // === TOPIC CRUD OPERATIONS ===
  
  /**
   * Get all topics for a specific course
   */
  getTopicsByCourse: async (courseId: number): Promise<TopicResponseDto[]> => {
    const response = await httpClient.get(`/Topics/by-course/${courseId}`);
    return response.data;
  },

  /**
   * Get a specific topic by ID
   */
  getTopicById: async (topicId: number): Promise<TopicResponseDto> => {
    const response = await httpClient.get(`/Topics/${topicId}`);
    return response.data;
  },

  /**
   * Create a new topic
   */
  createTopic: async (topicData: CreateTopicDto): Promise<TopicResponseDto> => {
    const response = await httpClient.post('/Topics', topicData);
    return response.data;
  },

  /**
   * Update an existing topic
   */
  updateTopic: async (topicId: number, topicData: UpdateTopicDto): Promise<TopicResponseDto> => {
    const response = await httpClient.put(`/Topics/${topicId}`, topicData);
    return response.data;
  },

  /**
   * Delete a topic
   */
  deleteTopic: async (topicId: number): Promise<void> => {
    await httpClient.delete(`/Topics/${topicId}`);
  },

  /**
   * Mark topic as completed
   */
  markTopicCompleted: async (topicId: number): Promise<void> => {
    await httpClient.post(`/Topics/${topicId}/complete`);
  },

  // === TOPIC STATISTICS ===
  
  /**
   * Get detailed statistics for a specific topic
   */
  getTopicStats: async (topicId: number): Promise<TopicStatsDto> => {
    const response = await httpClient.get(`/Topics/${topicId}/stats`);
    return response.data;
  },

  /**
   * Get course-wide topic statistics
   */
  getCourseTopicStats: async (courseId: number): Promise<CourseTopicStatsDto> => {
    const response = await httpClient.get(`/Topics/course/${courseId}/stats`);
    return response.data;
  },

  // === BULK OPERATIONS ===
  
  /**
   * Update multiple topics at once
   */
  bulkUpdateTopics: async (updates: BulkUpdateTopicDto[]): Promise<void> => {
    await httpClient.put('/Topics/bulk', updates);
  },

  // === COURSE OPERATIONS (for sidebar) ===
  
  /**
   * Get all courses for the current user
   */
  getCourses: async (): Promise<CourseResponseDto[]> => {
    const response = await httpClient.get('/Courses');
    return response.data;
  },

  /**
   * Get a specific course by ID
   */
  getCourseById: async (courseId: number): Promise<CourseResponseDto> => {
    const response = await httpClient.get(`/Courses/${courseId}`);
    return response.data;
  }
};

/**
 * Helper functions for Topic operations
 */
export const topicHelpers = {
  /**
   * Build hierarchical topic tree from flat list
   */
  buildTopicTree: (topics: TopicResponseDto[]): TopicResponseDto[] => {
    const topicMap = new Map<number, TopicResponseDto>();
    const rootTopics: TopicResponseDto[] = [];

    // First pass: create map of all topics
    topics.forEach(topic => {
      topicMap.set(topic.id, { ...topic, childTopics: [] });
    });

    // Second pass: build hierarchy
    topics.forEach(topic => {
      const topicWithChildren = topicMap.get(topic.id)!;
      
      if (topic.parentTopicId) {
        const parent = topicMap.get(topic.parentTopicId);
        if (parent) {
          parent.childTopics = parent.childTopics || [];
          parent.childTopics.push(topicWithChildren);
        }
      } else {
        rootTopics.push(topicWithChildren);
      }
    });

    // Sort by orderIndex
    const sortTopics = (topics: TopicResponseDto[]) => {
      topics.sort((a, b) => a.orderIndex - b.orderIndex);
      topics.forEach(topic => {
        if (topic.childTopics && topic.childTopics.length > 0) {
          sortTopics(topic.childTopics);
        }
      });
    };

    sortTopics(rootTopics);
    return rootTopics;
  },

  /**
   * Calculate total estimated time for topics
   */
  calculateTotalTime: (topics: TopicResponseDto[]): number => {
    return topics.reduce((total, topic) => {
      let topicTime = topic.estimatedTimeMinutes;
      if (topic.childTopics && topic.childTopics.length > 0) {
        topicTime += topicHelpers.calculateTotalTime(topic.childTopics);
      }
      return total + topicTime;
    }, 0);
  },

  /**
   * Count completed topics
   */
  countCompletedTopics: (topics: TopicResponseDto[]): number => {
    return topics.reduce((count, topic) => {
      let completed = topic.isCompleted ? 1 : 0;
      if (topic.childTopics && topic.childTopics.length > 0) {
        completed += topicHelpers.countCompletedTopics(topic.childTopics);
      }
      return count + completed;
    }, 0);
  },

  /**
   * Format time in minutes to readable format
   */
  formatTime: (minutes: number): string => {
    if (minutes < 60) {
      return `${minutes} phút`;
    }
    const hours = Math.floor(minutes / 60);
    const remainingMinutes = minutes % 60;
    return `${hours}h ${remainingMinutes > 0 ? remainingMinutes + 'm' : ''}`.trim();
  }
};

export default topicApi;