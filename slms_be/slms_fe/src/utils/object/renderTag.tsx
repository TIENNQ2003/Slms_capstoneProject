export function renderTag(label: string, color: string) {
  return (
    <span
      style={{
        backgroundColor: color,
        color: 'white',
        padding: '3px 8px',
        borderRadius: '999px',
        fontSize: '15px',
        whiteSpace: 'nowrap',
      }}
    >
      {label}
    </span>
  );
}
