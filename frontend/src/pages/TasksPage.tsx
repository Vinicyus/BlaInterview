import { useCallback, useEffect, useState } from 'react';
import { useNavigate } from 'react-router-dom';
import { tasksApi } from '../api/tasksApi';
import TaskCard from '../components/TaskCard';
import TaskForm from '../components/TaskForm';
import { useAuth } from '../context/AuthContext';
import type { CreateTaskRequest, Task } from '../types';

export default function TasksPage() {
  const { user } = useAuth();
  const navigate = useNavigate();
  const [tasks, setTasks] = useState<Task[]>([]);
  const [loading, setLoading] = useState(true);
  const [showForm, setShowForm] = useState(false);
  const [editingTask, setEditingTask] = useState<Task | null>(null);
  const [error, setError] = useState('');

  useEffect(() => {
    if (!user) { navigate('/login'); return; }
    loadTasks();
  }, [user]);

  const loadTasks = useCallback(async () => {
    setLoading(true);
    try {
      const data = await tasksApi.getAll();
      setTasks(data);
    } catch {
      setError('Failed to load tasks.');
    } finally {
      setLoading(false);
    }
  }, []);

  const handleCreate = async (data: CreateTaskRequest) => {
    const created = await tasksApi.create(data);
    setTasks((prev) => [created, ...prev]);
    setShowForm(false);
  };

  const handleUpdate = async (data: CreateTaskRequest) => {
    if (!editingTask) return;
    const updated = await tasksApi.update(editingTask.id, data);
    setTasks((prev) => prev.map((t) => (t.id === updated.id ? updated : t)));
    setEditingTask(null);
  };

  const handleDelete = async (id: string) => {
    if (!confirm('Delete this task?')) return;
    await tasksApi.delete(id);
    setTasks((prev) => prev.filter((t) => t.id !== id));
  };

  return (
    <div className="tasks-page">
      <div className="tasks-header">
        <h1>My Tasks</h1>
        <button className="btn btn-primary" onClick={() => { setShowForm(true); setEditingTask(null); }}>
          + New Task
        </button>
      </div>

      {error && <p className="form-error">{error}</p>}

      {(showForm || editingTask) && (
        <div className="task-form-container">
          <h2>{editingTask ? 'Edit Task' : 'New Task'}</h2>
          <TaskForm
            initial={editingTask ?? undefined}
            onSubmit={editingTask ? handleUpdate : handleCreate}
            onCancel={() => { setShowForm(false); setEditingTask(null); }}
          />
        </div>
      )}

      {loading ? (
        <p className="loading-text">Loading tasks...</p>
      ) : tasks.length === 0 ? (
        <p className="empty-text">No tasks yet. Create your first one!</p>
      ) : (
        <div className="tasks-grid">
          {tasks.map((task) => (
            <TaskCard
              key={task.id}
              task={task}
              onEdit={(t) => { setEditingTask(t); setShowForm(false); }}
              onDelete={handleDelete}
            />
          ))}
        </div>
      )}
    </div>
  );
}
