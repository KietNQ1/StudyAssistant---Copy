import React from "react";

export default function Pagination({
  currentPage,
  totalPages,
  onPageChange,
}: {
  currentPage: number;
  totalPages: number;
  onPageChange: (page: number) => void;
}) {
  if (totalPages <= 1) return null;

  const pages = Array.from({ length: totalPages }, (_, i) => i + 1);

  const goFirst = () => onPageChange(1);
  const goLast = () => onPageChange(totalPages);
  const goPrev = () => currentPage > 1 && onPageChange(currentPage - 1);
  const goNext = () =>
    currentPage < totalPages && onPageChange(currentPage + 1);

  const baseBtn: React.CSSProperties = {
    border: "1px solid #ccc",
    borderRadius: 4,
    padding: "4px 10px",
    margin: "0 4px",
    background: "#fff",
    cursor: "pointer",
    fontSize: 13,
  };

  const disabledBtn: React.CSSProperties = {
    ...baseBtn,
    opacity: 0.5,
    cursor: "not-allowed",
  };

  return (
    <div style={{ marginTop: 24, textAlign: "center" }}>
      <button
        style={currentPage === 1 ? disabledBtn : baseBtn}
        disabled={currentPage === 1}
        onClick={goFirst}
      >
        {"<<"}
      </button>
      <button
        style={currentPage === 1 ? disabledBtn : baseBtn}
        disabled={currentPage === 1}
        onClick={goPrev}
      >
        {"<"}
      </button>

      {pages.map((p) => (
        <button
          key={p}
          style={{
            ...baseBtn,
            background: p === currentPage ? "#000" : "#fff",
            color: p === currentPage ? "#fff" : "#000",
          }}
          onClick={() => onPageChange(p)}
        >
          {p}
        </button>
      ))}

      <button
        style={currentPage === totalPages ? disabledBtn : baseBtn}
        disabled={currentPage === totalPages}
        onClick={goNext}
      >
        {">"}
      </button>
      <button
        style={currentPage === totalPages ? disabledBtn : baseBtn}
        disabled={currentPage === totalPages}
        onClick={goLast}
      >
        {">>"}
      </button>
    </div>
  );
}
