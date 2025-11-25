import React from 'react';
import { Tree, Typography, Progress, Button, Badge } from 'antd';
import { CheckCircleOutlined, PlayCircleOutlined, PlusOutlined, ClockCircleOutlined } from '@ant-design/icons';
import { TopicResponseDto, CourseResponseDto } from '../../types/topic';
import { topicHelpers } from '../../api/topicApi';

const { Title, Text } = Typography;

interface TopicSidebarProps {
  course: CourseResponseDto | null;
  topics: TopicResponseDto[];
  selectedTopicId: number | null;
  onTopicSelect: (topicId: number) => void;
  onAddTopic?: () => void;
  loading?: boolean;
}

interface TreeNodeData {
  key: string;
  title: React.ReactNode;
  children?: TreeNodeData[];
  isCompleted: boolean;
  estimatedTime: number;
}

const TopicSidebar: React.FC<TopicSidebarProps> = ({
  course,
  topics,
  selectedTopicId,
  onTopicSelect,
  onAddTopic,
  loading = false
}) => {
  
  const buildTreeData = (topics: TopicResponseDto[]): TreeNodeData[] => {
    return topics.map(topic => ({
      key: topic.id.toString(),
      title: (
        <div className="flex items-center justify-between py-1 px-2 hover:bg-black/5 rounded">
          <div className="flex items-center space-x-2 flex-1">

            {topic.isCompleted ? (
              <CheckCircleOutlined className="text-black text-sm" />
            ) : (
              <PlayCircleOutlined className="text-black/40 text-sm" />
            )}

            <span 
              className={`text-sm ${topic.isCompleted ? 'text-black line-through' : 'text-black'}`}
              title={topic.description || topic.title}
            >
              {topic.title}
            </span>
          </div>

          {topic.estimatedTimeMinutes > 0 && (
            <Badge 
              count={topicHelpers.formatTime(topic.estimatedTimeMinutes)} 
              color="black"
              className="text-xs"
            />
          )}
        </div>
      ),
      children: topic.childTopics && topic.childTopics.length > 0 
        ? buildTreeData(topic.childTopics) 
        : undefined,
      isCompleted: topic.isCompleted,
      estimatedTime: topic.estimatedTimeMinutes
    }));
  };

  const handleSelect = (selectedKeys: React.Key[]) => {
    if (selectedKeys.length > 0) {
      const topicId = parseInt(selectedKeys[0] as string);
      onTopicSelect(topicId);
    }
  };

  const calculateProgress = () => {
    if (!topics || topics.length === 0) return { percentage: 0, completed: 0, total: 0 };
    
    const completed = topicHelpers.countCompletedTopics(topics);
    const total = topics.length;
    const percentage = total > 0 ? Math.round((completed / total) * 100) : 0;
    
    return { percentage, completed, total };
  };

  const progress = calculateProgress();
  const totalTime = topicHelpers.calculateTotalTime(topics);

  return (
    <div className="w-72 bg-white border-r border-black flex flex-col h-full">

      <div className="p-6 border-b border-black bg-white">
        <div>
          <Title level={4} className="text-black m-0 mb-3 text-lg font-semibold">
            {course?.title || 'Course Title'}
          </Title>

          <div className="text-sm text-black mb-2">
            Tiến độ học tập {progress.completed}/{progress.total} topics
          </div>

          <Progress 
            percent={progress.percentage} 
            strokeColor="#000000"
            trailColor="#ffffff"
            size="small"
            showInfo={false}
          />

          <div className="flex items-center mt-3 text-sm text-black">
            <ClockCircleOutlined className="mr-1" />
            <span>Tổng thời gian: {topicHelpers.formatTime(totalTime)}</span>
          </div>
        </div>
      </div>

      <div className="flex-1 overflow-auto">
        {loading ? (
          <div className="flex justify-center py-8">
            <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-black"></div>
          </div>
        ) : topics && topics.length > 0 ? (
          <div className="py-2">
            {topics.map((topic, index) => (
              <div 
                key={topic.id}
                onClick={() => onTopicSelect(topic.id)}
                className={`
                  px-6 py-3 cursor-pointer border-b border-black hover:bg-black/5 transition-colors
                  ${selectedTopicId === topic.id ? 'bg-black/10 border-r-4 border-black' : ''}
                `}
              >
                <div className="flex items-start space-x-3">

                  <div className="w-6 h-6 rounded-full bg-black/10 flex items-center justify-center text-xs font-medium text-black flex-shrink-0 mt-0.5">
                    {index + 1}
                  </div>

                  <div className="flex-1 min-w-0">

                    <div className={`text-sm font-medium ${selectedTopicId === topic.id ? 'text-black' : 'text-black'} mb-1`}>
                      {topic.title}
                    </div>

                    {topic.description && (
                      <div className="text-xs text-black/60 line-clamp-2">
                        {topic.description}
                      </div>
                    )}

                    <div className="flex items-center justify-between mt-2">

                      {topic.estimatedTimeMinutes > 0 && (
                        <span className="text-xs text-black/50">
                          {topicHelpers.formatTime(topic.estimatedTimeMinutes)}
                        </span>
                      )}

                      <div className="flex items-center">
                        {topic.isCompleted ? (
                          <CheckCircleOutlined className="text-black text-sm" />
                        ) : (
                          <div className="w-4 h-4 border-2 border-black rounded-full"></div>
                        )}
                      </div>
                    </div>
                  </div>
                </div>
              </div>
            ))}
          </div>
        ) : (
          <div className="text-center py-12 px-6 text-black">
            <Text>Chưa có topics trong course này</Text>
            {onAddTopic && (
              <div className="mt-4">
                <Button 
                  type="primary" 
                  icon={<PlusOutlined />} 
                  onClick={onAddTopic}
                  className="bg-black text-white hover:!bg-white hover:!text-black border-black"
                >
                  Tạo topic đầu tiên
                </Button>
              </div>
            )}
          </div>
        )}
      </div>
    </div>
  );
};

export default TopicSidebar;
