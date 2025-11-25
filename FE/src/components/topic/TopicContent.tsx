import React from 'react';
import { Typography, Button } from 'antd';
import { 
  CheckCircleOutlined, 
  ClockCircleOutlined, 
  BookOutlined,
  ArrowLeftOutlined,
  ArrowRightOutlined
} from '@ant-design/icons';
import { TopicResponseDto } from '../../types/topic';
import { topicHelpers } from '../../api/topicApi';
import './Topic.css';

const { Title, Text, Paragraph } = Typography;

interface TopicContentProps {
  topic: TopicResponseDto | null;
  loading?: boolean;
  onMarkCompleted?: (topicId: number) => void;
  onEdit?: (topicId: number) => void;
  onPreviousTopic?: () => void;
  onNextTopic?: () => void;
  hasPrevious?: boolean;
  hasNext?: boolean;
}

const TopicContent: React.FC<TopicContentProps> = ({
  topic,
  loading = false,
  onMarkCompleted,
  onEdit,
  onPreviousTopic,
  onNextTopic,
  hasPrevious = false,
  hasNext = false
}) => {

  if (loading) {
    return (
      <div className="topic-loading-container">
        <div className="topic-loading-spinner"></div>
      </div>
    );
  }

  if (!topic) {
    return (
      <div className="topic-empty-container">
        <BookOutlined className="topic-empty-icon" />
        <Title level={3} className="topic-empty-title">Chọn một topic để bắt đầu học</Title>
        <Text className="topic-empty-text">Hãy chọn một topic từ danh sách bên trái để xem nội dung chi tiết</Text>
      </div>
    );
  }

  const renderContent = () => {
    if (!topic.content) {
      return (
        <div className="topic-empty-content">
          <Text className="text-lg">Topic này chưa có nội dung</Text>
        </div>
      );
    }

    return (
      <div 
        className="topic-prose-content"
        dangerouslySetInnerHTML={{ __html: topic.content }}
      />
    );
  };

  const handleMarkCompleted = () => {
    if (onMarkCompleted && !topic.isCompleted) {
      onMarkCompleted(topic.id);
    }
  };

  return (
    <div className="topic-content-main">
      <div className="topic-content-container">

        <div className="topic-header">
          <Title level={2} className="topic-title">
            {topic.title}
          </Title>
          
          {topic.description && (
            <Paragraph className="topic-description">
              {topic.description}
            </Paragraph>
          )}
          
          <div className="topic-meta">

            {topic.estimatedTimeMinutes > 0 && (
              <div className="topic-meta-item">
                <ClockCircleOutlined />
                <span>{topicHelpers.formatTime(topic.estimatedTimeMinutes)}</span>
              </div>
            )}

            {topic.isCompleted ? (
              <div className="topic-meta-item">
                <CheckCircleOutlined />
                <span>Đã hoàn thành</span>
              </div>
            ) : (
              <div className="topic-meta-item">
                <div className="topic-status-indicator"></div>
                <span>Đang học</span>
              </div>
            )}
          </div>
        </div>

        <div className="topic-content-body">
          {renderContent()}
        </div>

        <div className="topic-actions">

          <div className="topic-nav-buttons">
            <Button 
              icon={<ArrowLeftOutlined />}
              disabled={!hasPrevious}
              onClick={onPreviousTopic}
              className="topic-nav-btn"
            >
              Previous
            </Button>
            
            <Button 
              type="default"
              icon={<ArrowRightOutlined />}
              disabled={!hasNext}
              onClick={onNextTopic}
              className="topic-nav-btn"
            >
              Next
            </Button>
          </div>
          
          <div>
            {!topic.isCompleted && onMarkCompleted && (
              <Button 
                type="primary"
                size="large"
                icon={<CheckCircleOutlined />}
                onClick={handleMarkCompleted}
                className="topic-complete-btn"
              >
                Mark Complete
              </Button>
            )}
            
            {topic.isCompleted && (
              <Button 
                size="large"
                icon={<CheckCircleOutlined />}
                disabled
                className="topic-completed-btn"
              >
                Completed
              </Button>
            )}
          </div>

        </div>
      </div>
    </div>
  );
};

export default TopicContent;
