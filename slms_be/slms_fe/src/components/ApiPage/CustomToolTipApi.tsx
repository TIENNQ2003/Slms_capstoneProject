export const CustomTooltipApi = ({ active, payload, label }: any) => {
  if (active && payload && payload.length) {
    return (
      <div style={{ background: '#fff', border: '1px solid #ccc', padding: 8 }}>
        <p><strong>Ngày:</strong> {label}</p>
        <p><strong>Sử dụng:</strong> {payload[0].value}</p>
      </div>
    );
  }

  return null;
};