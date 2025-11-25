import React from "react";
import { Card, Tooltip } from "antd";
import {
  UserOutlined,
  LikeOutlined,
  MessageOutlined,
  BookOutlined,
  ShareAltOutlined,
} from "@ant-design/icons";
import { CourseCardDto } from "../../types/course";

function formatTimeAgo(dateStr: string) {
  const created = new Date(dateStr);
  const diffMs = Date.now() - created.getTime();
  const diffHours = Math.floor(diffMs / (1000 * 60 * 60));

  if (diffHours < 1) return "less than 1 hour ago";
  if (diffHours === 1) return "about 1 hour ago";
  if (diffHours < 24) return `about ${diffHours} hours ago`;
  const diffDays = Math.floor(diffHours / 24);
  return `about ${diffDays} day${diffDays > 1 ? "s" : ""} ago`;
}

export default function CourseCard({ data }: { data: CourseCardDto }) {
  return (
    <Card
      hoverable
      style={{
        borderRadius: 18,
        boxShadow: "0 2px 8px rgba(0,0,0,0.08)",
        border: "1px solid #eee",
        paddingTop: 8,
      }}
      bodyStyle={{ padding: "8px 12px 10px" }}
      cover={
        <div
          style={{
            padding: "0 12px 10px",
            marginTop: 8,
          }}
        >
          <img
            src={data.thumbnailUrl || "/placeholder.png"}
            style={{
              width: "100%",
              height: 150,
              objectFit: "cover",
              borderRadius: 12,
            }}
          />
        </div>
      }
    >
      {/* Top: avatar + name + time */}
      <div
        style={{
          display: "flex",
          alignItems: "center",
          gap: 8,
          marginBottom: 4,
          padding: "0 4px",
        }}
      >
        {data.authorAvatarUrl ? (
          <img
            src={data.authorAvatarUrl}
            style={{
              width: 28,
              height: 28,
              borderRadius: "50%",
              objectFit: "cover",
            }}
          />
        ) : (
          <UserOutlined style={{ fontSize: 24 }} />
        )}

        <div style={{ display: "flex", flexDirection: "column" }}>
          <span
            style={{
              fontWeight: 600,
              fontSize: 14,
            }}
          >
            {data.authorName}
          </span>
          <span
            style={{
              fontSize: 11,
              color: "#777",
            }}
          >
            {formatTimeAgo(data.createdAt)}
          </span>
        </div>
      </div>

      {/* Title */}
      <div
        style={{
          fontSize: 14,
          fontWeight: 600,
          marginTop: 4,
          padding: "0 4px",
        }}
      >
        {data.title}
      </div>

      {/* Description */}
      <div
        style={{
          fontSize: 12,
          color: "#666",
          marginTop: 4,
          padding: "0 4px",
          minHeight: 32,
        }}
      >
        {data.description ? `${data.description.slice(0, 60)}...` : ""}
      </div>

      {/* Actions row giống hình */}
      <div
        style={{
          marginTop: 10,
          paddingTop: 6,
          borderTop: "1px solid #eee",
          display: "flex",
          justifyContent: "space-around",
          fontSize: 18,
        }}
      >
        <Tooltip title="Like">
          <LikeOutlined />
        </Tooltip>
        <Tooltip title="Comment">
          <MessageOutlined />
        </Tooltip>
        <Tooltip title="Save">
          <BookOutlined />
        </Tooltip>
        <Tooltip title="Share">
          <ShareAltOutlined />
        </Tooltip>
      </div>
    </Card>
  );
}
