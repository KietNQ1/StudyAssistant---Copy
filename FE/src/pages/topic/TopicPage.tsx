import React, { useState, useEffect, useCallback } from 'react';
import { message, Layout } from 'antd';
import TopicSidebar from '../../components/topic/TopicSidebar';
import TopicContent from '../../components/topic/TopicContent';
import { topicApi, topicHelpers } from '../../api/topicApi';
import { mockCourse, mockTopics } from '../../utils/mockData';
import { 
  TopicResponseDto, 
  CourseResponseDto, 
  TopicPageState 
} from '../../types/topic';

const { Content } = Layout;

/**
 * Main Topic Learning Page
 * Implements the Figma design with sidebar + content layout
 */
const TopicPage: React.FC = () => {
  const [state, setState] = useState<TopicPageState>({
    selectedCourseId: null,
    selectedTopicId: null,
    topics: [],
    currentTopic: null,
    loading: false,
    error: null
  });
  
  const [courses, setCourses] = useState<CourseResponseDto[]>([]);
  const [currentCourse, setCurrentCourse] = useState<CourseResponseDto | null>(null);
  const [topicTree, setTopicTree] = useState<TopicResponseDto[]>([]);
  const [flatTopics, setFlatTopics] = useState<TopicResponseDto[]>([]);

  /**
   * Load all courses for user
   */
  const loadCourses = useCallback(async () => {
    try {
      // First try to load from API
      const coursesData = await topicApi.getCourses();
      setCourses(coursesData);
      
      // Auto-select first course if available
      if (coursesData.length > 0 && !state.selectedCourseId) {
        const firstCourse = coursesData[0];
        setState(prev => ({ ...prev, selectedCourseId: firstCourse.id }));
        setCurrentCourse(firstCourse);
      }
    } catch (error) {
      console.error('Failed to load courses, using mock data:', error);
      
      // Fallback to mock data for UI testing
      const mockCourseData = [mockCourse];
      setCourses(mockCourseData);
      setCurrentCourse(mockCourse);
      setState(prev => ({ ...prev, selectedCourseId: mockCourse.id }));
      
      // Load mock topics
      const tree = topicHelpers.buildTopicTree(mockTopics);
      setTopicTree(tree);
      setFlatTopics(mockTopics);
      setState(prev => ({ 
        ...prev, 
        topics: mockTopics,
        currentTopic: mockTopics[1], // Select topic with content
        selectedTopicId: mockTopics[1]?.id,
        loading: false 
      }));
    }
  }, [state.selectedCourseId]);

  /**
   * Load topics for selected course
   */
  const loadTopics = useCallback(async (courseId: number) => {
    if (!courseId) return;
    
    setState(prev => ({ ...prev, loading: true, error: null }));
    
    try {
      const topicsData = await topicApi.getTopicsByCourse(courseId);
      const tree = topicHelpers.buildTopicTree(topicsData);
      
      setTopicTree(tree);
      setFlatTopics(topicsData);
      setState(prev => ({ 
        ...prev, 
        topics: topicsData,
        loading: false 
      }));
      
      // Auto-select first topic if no topic is selected
      if (topicsData.length > 0 && !state.selectedTopicId) {
        const firstTopic = tree[0]; // First root topic
        handleTopicSelect(firstTopic.id);
      }
    } catch (error) {
      console.error('Failed to load topics:', error);
      setState(prev => ({ 
        ...prev, 
        loading: false, 
        error: 'Không thể tải danh sách topics' 
      }));
      message.error('Không thể tải danh sách topics');
    }
  }, [state.selectedTopicId]);

  /**
   * Load specific topic details
   */
  const loadTopicDetails = useCallback(async (topicId: number) => {
    try {
      setState(prev => ({ ...prev, loading: true }));
      const topicData = await topicApi.getTopicById(topicId);
      setState(prev => ({ 
        ...prev, 
        currentTopic: topicData,
        selectedTopicId: topicId,
        loading: false 
      }));
    } catch (error) {
      console.error('Failed to load topic details:', error);
      setState(prev => ({ ...prev, loading: false }));
      message.error('Không thể tải chi tiết topic');
    }
  }, []);

  /**
   * Handle topic selection from sidebar
   */
  const handleTopicSelect = useCallback((topicId: number) => {
    loadTopicDetails(topicId);
  }, [loadTopicDetails]);

  /**
   * Mark topic as completed
   */
  const handleMarkCompleted = useCallback(async (topicId: number) => {
    try {
      await topicApi.markTopicCompleted(topicId);
      
      // Update local state
      setState(prev => ({
        ...prev,
        currentTopic: prev.currentTopic 
          ? { ...prev.currentTopic, isCompleted: true }
          : null,
        topics: prev.topics.map(topic => 
          topic.id === topicId ? { ...topic, isCompleted: true } : topic
        )
      }));
      
      // Reload topics to get updated tree
      if (state.selectedCourseId) {
        loadTopics(state.selectedCourseId);
      }
      
      message.success('Đã đánh dấu topic hoàn thành!');
    } catch (error) {
      console.error('Failed to mark topic as completed:', error);
      message.error('Không thể đánh dấu hoàn thành');
    }
  }, [state.selectedCourseId, loadTopics]);

  /**
   * Navigate to previous topic
   */
  const handlePreviousTopic = useCallback(() => {
    if (!state.selectedTopicId || flatTopics.length === 0) return;
    
    const currentIndex = flatTopics.findIndex(topic => topic.id === state.selectedTopicId);
    if (currentIndex > 0) {
      const previousTopic = flatTopics[currentIndex - 1];
      handleTopicSelect(previousTopic.id);
    }
  }, [state.selectedTopicId, flatTopics, handleTopicSelect]);

  /**
   * Navigate to next topic
   */
  const handleNextTopic = useCallback(() => {
    if (!state.selectedTopicId || flatTopics.length === 0) return;
    
    const currentIndex = flatTopics.findIndex(topic => topic.id === state.selectedTopicId);
    if (currentIndex < flatTopics.length - 1) {
      const nextTopic = flatTopics[currentIndex + 1];
      handleTopicSelect(nextTopic.id);
    }
  }, [state.selectedTopicId, flatTopics, handleTopicSelect]);

  /**
   * Check navigation availability
   */
  const getNavigationState = () => {
    if (!state.selectedTopicId || flatTopics.length === 0) {
      return { hasPrevious: false, hasNext: false };
    }
    
    const currentIndex = flatTopics.findIndex(topic => topic.id === state.selectedTopicId);
    return {
      hasPrevious: currentIndex > 0,
      hasNext: currentIndex < flatTopics.length - 1
    };
  };

  const { hasPrevious, hasNext } = getNavigationState();

  // Load courses on component mount
  useEffect(() => {
    loadCourses();
  }, [loadCourses]);

  // Load topics when course changes
  useEffect(() => {
    if (state.selectedCourseId) {
      loadTopics(state.selectedCourseId);
    }
  }, [state.selectedCourseId, loadTopics]);

  return (
    <Layout className="h-screen bg-gray-50">
      <div className="flex h-full">
        {/* Left Sidebar - Course Navigation */}
        <TopicSidebar
          course={currentCourse}
          topics={topicTree}
          selectedTopicId={state.selectedTopicId}
          onTopicSelect={handleTopicSelect}
          loading={state.loading}
        />
        
        {/* Right Content - Topic Details */}
        <Content className="flex-1">
          <TopicContent
            topic={state.currentTopic}
            loading={state.loading}
            onMarkCompleted={handleMarkCompleted}
            onPreviousTopic={handlePreviousTopic}
            onNextTopic={handleNextTopic}
            hasPrevious={hasPrevious}
            hasNext={hasNext}
          />
        </Content>
      </div>
    </Layout>
  );
};

export default TopicPage;