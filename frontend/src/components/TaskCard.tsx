import type { Task } from '../types';

interface TaskCardProps {
  task: Task;
  onEdit: (task: Task) => void;
  onDelete: (id: string) => void;
}

const STATUS_COLORS: Record<string, string> = {
  Pending: '#f0ad4e',
  InProgress: '#5bc0de',
  Completed: '#5cb85c',
  Cancelled: '#d9534f',
};

export default function TaskCard({ task, onEdit, onDelete }: TaskCardProps) {
  const dueDate = new Date(task.dueDate).toLocaleDateString();
  const color = STATUS_COLORS[task.status] ?? '#888';

  return (
    <div className="task-card">
      <div className="task-card-header">
        <h3 className="task-title">{task.title}</h3>
        <span className="task-status" style={{ backgroundColor: color }}>{task.status}</span>
      </div>
      {task.description && <p className="task-description">{task.description}</p>}
      <p className="task-due">Due: {dueDate}</p>
      <div className="task-card-actions">
        <button className="btn btn-secondary btn-sm" onClick={() => onEdit(task)}>Edit</button>
        <button className="btn btn-danger btn-sm" onClick={() => onDelete(task.id)}>Delete</button>
      </div>
    </div>
  );
}
