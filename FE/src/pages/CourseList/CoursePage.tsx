import React, { useEffect, useState } from "react";
import { Spin } from "antd";
import courseApi from "../../api/courseApi";
import { CourseCardDto } from "../../types/course";
import CourseCard from "../../components/MyCourse/CourseCard";
import Pagination from "../../components/MyCourse/Pagination";

export default function MyCoursesPage() {
  const [courses, setCourses] = useState<CourseCardDto[]>([]);
  const [loading, setLoading] = useState(true);
  const [page, setPage] = useState(1);
  const pageSize = 6; // giống hình: 3 cột x 2 hàng

  useEffect(() => {
    const load = async () => {
      setLoading(true);
      try {
        const data = await courseApi.getMyCourses();
        setCourses(data);
      } finally {
        setLoading(false);
      }
    };
    load();
  }, []);

  if (loading) {
    return (
      <div
        style={{
          minHeight: "300px",
          display: "flex",
          justifyContent: "center",
          alignItems: "center",
        }}
      >
        <Spin size="large" />
      </div>
    );
  }

  const totalPages = Math.ceil(courses.length / pageSize);
  const startIdx = (page - 1) * pageSize;
  const currentCourses = courses.slice(startIdx, startIdx + pageSize);

  return (
    <div style={{ padding: "24px 40px" }}>
      {/* Tabs My Courses / Courses giống phần trên hình */}
      <div style={{ marginBottom: 24 }}>
        <button
          style={{
            padding: "6px 16px",
            borderRadius: 20,
            border: "1px solid #000",
            background: "#000",
            color: "#fff",
            fontWeight: 600,
            marginRight: 8,
            cursor: "pointer",
          }}
        >
          My Courses
        </button>
        <button
          style={{
            padding: "6px 16px",
            borderRadius: 20,
            border: "1px solid #000",
            background: "#fff",
            color: "#000",
            fontWeight: 500,
            cursor: "pointer",
          }}
        >
          Courses
        </button>
      </div>

      {/* Grid courses */}
      <div
        style={{
          display: "grid",
          gridTemplateColumns: "repeat(auto-fill, minmax(260px, 1fr))",
          gap: "20px",
        }}
      >
        {currentCourses.map((c) => (
          <CourseCard key={c.id} data={c} />
        ))}
      </div>

      {/* Pagination dưới */}
      <Pagination
        currentPage={page}
        totalPages={totalPages}
        onPageChange={setPage}
      />
    </div>
  );
}
