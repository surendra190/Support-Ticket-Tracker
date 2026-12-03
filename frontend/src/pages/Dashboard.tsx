// import { useCallback, useEffect, useState } from "react";
// import {
//   Search,
//   Plus,
//   Trash2,
//   Ticket as TicketIcon,
//   RefreshCw,
// } from "lucide-react";

// import type {
//   Ticket,
//   TicketStatus,
//   TicketPriority,
//   TicketSummary,
// } from "./models/ticket";

// import { ticketService } from "./services/ticketService";
// import "./App.css";

// const emptySummary: TicketSummary = {
//   byStatus: {
//     open: 0,
//     in_progress: 0,
//     closed: 0,
//   },
//   byPriority: {
//     low: 0,
//     medium: 0,
//     high: 0,
//   },
// };

// function App() {
//   const [tickets, setTickets] = useState<Ticket[]>([]);
//   const [summary, setSummary] = useState<TicketSummary>(emptySummary);

//   const [search, setSearch] = useState("");
//   const [status, setStatus] = useState<TicketStatus | "">("");

//   const [title, setTitle] = useState("");
//   const [description, setDescription] = useState("");
//   const [priority, setPriority] = useState<TicketPriority>("medium");

//   const [loading, setLoading] = useState(true);
//   const [saving, setSaving] = useState(false);
//   const [error, setError] = useState("");

//   const loadData = useCallback(async () => {
//     try {
//       setLoading(true);
//       setError("");

//       const [ticketResponse, summaryResponse] = await Promise.all([
//         ticketService.getTickets({
//           search: search || undefined,
//           status: status || undefined,
//           page: 1,
//           pageSize: 20,
//         }),
//         ticketService.getSummary(),
//       ]);

//       setTickets(ticketResponse.items);
//       setSummary(summaryResponse);
//     } catch {
//       setError("Unable to load tickets. Please check the API connection.");
//     } finally {
//       setLoading(false);
//     }
//   }, [search, status]);

//   useEffect(() => {
//     void loadData();
//   }, [loadData]);

//   const handleCreate = async (event: React.FormEvent<HTMLFormElement>) => {
//     event.preventDefault();

//     if (!title.trim() || title.trim().length > 120) {
//       setError("Title is required and must not exceed 120 characters.");
//       return;
//     }

//     try {
//       setSaving(true);
//       setError("");

//       await ticketService.createTicket({
//         title: title.trim(),
//         description: description.trim(),
//         priority,
//       });

//       setTitle("");
//       setDescription("");
//       setPriority("medium");

//       await loadData();
//     } catch {
//       setError("Unable to create ticket. Please try again.");
//     } finally {
//       setSaving(false);
//     }
//   };

//   const handleStatusChange = async (
//     ticket: Ticket,
//     newStatus: TicketStatus,
//   ) => {
//     try {
//       setError("");

//       await ticketService.updateTicket(ticket.id, {
//         title: ticket.title,
//         description: ticket.description,
//         priority: ticket.priority,
//         status: newStatus,
//       });

//       await loadData();
//     } catch {
//       setError("Unable to update ticket status.");
//     }
//   };

//   const handleDelete = async (id: number) => {
//     if (!window.confirm("Are you sure you want to delete this ticket?")) {
//       return;
//     }

//     try {
//       setError("");
//       await ticketService.deleteTicket(id);
//       await loadData();
//     } catch {
//       setError("Unable to delete ticket.");
//     }
//   };

//   return (
//     <main className="app-container">
//       <header className="app-header">
//         <div>
//           <h1>
//             <TicketIcon size={25} /> Support Ticket Tracker
//           </h1>
//           <p>Manage and track your support requests</p>
//         </div>

//         <button className="refresh-button" onClick={() => void loadData()}>
//           <RefreshCw size={16} /> Refresh
//         </button>
//       </header>

//       {error && <div className="error-message">{error}</div>}

//       <section className="summary-grid">
//         <SummaryCard label="Open" value={summary.byStatus.open} />
//         <SummaryCard label="In Progress" value={summary.byStatus.in_progress} />
//         <SummaryCard label="Closed" value={summary.byStatus.closed} />
//         <SummaryCard label="High Priority" value={summary.byPriority.high} />
//       </section>

//       <section className="content-grid">
//         <div className="panel ticket-panel">
//           <h2>Support Tickets</h2>

//           <div className="filters">
//             <div className="search-box">
//               <Search size={18} />
//               <input
//                 value={search}
//                 onChange={(e) => setSearch(e.target.value)}
//                 placeholder="Search by title..."
//               />
//             </div>

//             <select
//               value={status}
//               onChange={(e) => setStatus(e.target.value as TicketStatus | "")}
//             >
//               <option value="">All statuses</option>
//               <option value="open">Open</option>
//               <option value="in_progress">In Progress</option>
//               <option value="closed">Closed</option>
//             </select>
//           </div>

//           {loading ? (
//             <p className="message">Loading tickets...</p>
//           ) : tickets.length === 0 ? (
//             <p className="message">No tickets found.</p>
//           ) : (
//             <div className="ticket-list">
//               {tickets.map((ticket) => (
//                 <article className="ticket-item" key={ticket.id}>
//                   <div className="ticket-details">
//                     <h3>{ticket.title}</h3>
//                     <p>{ticket.description || "No description provided."}</p>

//                     <div className="ticket-meta">
//                       <span className={`priority ${ticket.priority}`}>
//                         {ticket.priority}
//                       </span>

//                       <span className="ticket-date">
//                         {new Date(ticket.createdAt).toLocaleDateString()}
//                       </span>
//                     </div>
//                   </div>

//                   <div className="ticket-actions">
//                     <select
//                       aria-label={`Status for ${ticket.title}`}
//                       value={ticket.status}
//                       onChange={(e) =>
//                         void handleStatusChange(
//                           ticket,
//                           e.target.value as TicketStatus,
//                         )
//                       }
//                     >
//                       <option value="open">Open</option>
//                       <option value="in_progress">In Progress</option>
//                       <option value="closed">Closed</option>
//                     </select>

//                     <button
//                       className="delete-button"
//                       aria-label={`Delete ${ticket.title}`}
//                       onClick={() => void handleDelete(ticket.id)}
//                     >
//                       <Trash2 size={17} />
//                     </button>
//                   </div>
//                 </article>
//               ))}
//             </div>
//           )}
//         </div>

//         <div className="panel create-panel">
//           <h2>
//             <Plus size={20} /> Create Ticket
//           </h2>

//           <form onSubmit={handleCreate}>
//             <label htmlFor="title">Title *</label>
//             <input
//               id="title"
//               value={title}
//               onChange={(e) => setTitle(e.target.value)}
//               maxLength={120}
//               required
//               placeholder="Enter ticket title"
//             />
//             <small>{title.length}/120 characters</small>

//             <label htmlFor="description">Description</label>
//             <textarea
//               id="description"
//               value={description}
//               onChange={(e) => setDescription(e.target.value)}
//               rows={5}
//               placeholder="Describe the issue..."
//             />

//             <label htmlFor="priority">Priority</label>
//             <select
//               id="priority"
//               value={priority}
//               onChange={(e) => setPriority(e.target.value as TicketPriority)}
//             >
//               <option value="low">Low</option>
//               <option value="medium">Medium</option>
//               <option value="high">High</option>
//             </select>

//             <button className="submit-button" disabled={saving}>
//               {saving ? "Creating..." : "Create Ticket"}
//             </button>
//           </form>
//         </div>
//       </section>
//     </main>
//   );
// }

// interface SummaryCardProps {
//   label: string;
//   value: number;
// }

// function SummaryCard({ label, value }: SummaryCardProps) {
//   return (
//     <div className="summary-card">
//       <span>{label}</span>
//       <strong>{value}</strong>
//     </div>
//   );
// }

// export default App;

import { useCallback, useEffect, useState } from "react";

import {
  Search,
  Plus,
  Trash2,
  Ticket as TicketIcon,
  RefreshCw,
} from "lucide-react";

import type {
  Ticket,
  TicketStatus,
  TicketPriority,
  TicketSummary,
} from "../models/ticket";

import { ticketService } from "../services/ticketService";
import "../App.css";

const emptySummary: TicketSummary = {
  byStatus: {
    Open: 0,
    InProgress: 0,
    Resolved: 0,
    Closed: 0,
  },
  byPriority: {
    Low: 0,
    Medium: 0,
    High: 0,
    Critical: 0,
  },
  totalTickets: 0,
};

function App() {
  const [tickets, setTickets] = useState<Ticket[]>([]);
  const [summary, setSummary] = useState<TicketSummary>(emptySummary);

  const [search, setSearch] = useState("");
  const [status, setStatus] = useState<TicketStatus | "">("");

  const [title, setTitle] = useState("");
  const [description, setDescription] = useState("");
  const [priority, setPriority] = useState<TicketPriority>("Medium");

  const [loading, setLoading] = useState(true);
  const [saving, setSaving] = useState(false);
  const [error, setError] = useState("");

  const loadData = useCallback(async () => {
    try {
      setLoading(true);
      setError("");

      const [ticketResponse, summaryResponse] = await Promise.all([
        ticketService.getTickets({
          search: search || undefined,
          status: status || undefined,
          page: 1,
          pageSize: 20,
        }),
        ticketService.getSummary(),
      ]);

      setTickets(ticketResponse.items);
      setSummary(summaryResponse);
    } catch {
      setError("Unable to load tickets. Please check the API connection.");
    } finally {
      setLoading(false);
    }
  }, [search, status]);

  useEffect(() => {
    void loadData();
  }, [loadData]);

  const handleCreate = async (event: React.FormEvent<HTMLFormElement>) => {
    event.preventDefault();

    if (!title.trim() || title.trim().length > 120) {
      setError("Title is required and must not exceed 120 characters.");
      return;
    }

    try {
      setSaving(true);
      setError("");

      await ticketService.createTicket({
        title: title.trim(),
        description: description.trim(),
        priority,
      });

      setTitle("");
      setDescription("");
      setPriority("Medium");

      await loadData();
    } catch {
      setError("Unable to create ticket. Please try again.");
    } finally {
      setSaving(false);
    }
  };

  const handleStatusChange = async (
    ticket: Ticket,
    newStatus: TicketStatus,
  ) => {
    try {
      setError("");

      await ticketService.updateTicket(ticket.id, {
        title: ticket.title,
        description: ticket.description,
        priority: ticket.priority,
        status: newStatus,
      });

      await loadData();
    } catch {
      setError("Unable to update ticket status.");
    }
  };

  const handleDelete = async (id: number) => {
    if (!window.confirm("Are you sure you want to delete this ticket?")) {
      return;
    }

    try {
      setError("");
      await ticketService.deleteTicket(id);
      await loadData();
    } catch {
      setError("Unable to delete ticket.");
    }
  };

  return (
    <main className="app-container">
      <header className="app-header">
        <div>
          <h1>
            <TicketIcon size={25} /> Support Ticket Tracker
          </h1>
          <p>Manage and track your support requests</p>
        </div>

        <button className="refresh-button" onClick={() => void loadData()}>
          <RefreshCw size={16} /> Refresh
        </button>
      </header>

      {error && <div className="error-message">{error}</div>}

      <section className="summary-grid">
        <SummaryCard label="Total Tickets" value={summary.totalTickets} />

        <SummaryCard label="Open" value={summary.byStatus.Open ?? 0} />

        <SummaryCard
          label="In Progress"
          value={summary.byStatus.InProgress ?? 0}
        />

        <SummaryCard label="Resolved" value={summary.byStatus.Resolved ?? 0} />

        <SummaryCard label="Closed" value={summary.byStatus.Closed ?? 0} />

        <SummaryCard
          label="Critical Priority"
          value={summary.byPriority.Critical ?? 0}
        />
      </section>
      <section className="content-grid">
        <div className="panel ticket-panel">
          <h2>Support Tickets</h2>

          <div className="filters">
            <div className="search-box">
              <Search size={18} />
              <input
                value={search}
                onChange={(e) => setSearch(e.target.value)}
                placeholder="Search by title..."
              />
            </div>

            <select
              value={status}
              onChange={(e) => setStatus(e.target.value as TicketStatus | "")}
            >
              <option value="">All statuses</option>
              <option value="Open">Open</option>
              <option value="InProgress">In Progress</option>
              <option value="Resolved">Resolved</option>
              <option value="Closed">Closed</option>
            </select>
          </div>

          {loading ? (
            <p className="message">Loading tickets...</p>
          ) : tickets.length === 0 ? (
            <p className="message">No tickets found.</p>
          ) : (
            <div className="ticket-list">
              {tickets.map((ticket) => (
                <article className="ticket-item" key={ticket.id}>
                  <div className="ticket-details">
                    <h3>{ticket.title}</h3>

                    <p>{ticket.description || "No description provided."}</p>

                    <div className="ticket-meta">
                      <span className={`priority ${ticket.priority}`}>
                        {ticket.priority}
                      </span>

                      <span className="ticket-date">
                        {new Date(ticket.createdAt).toLocaleDateString()}
                      </span>
                    </div>
                  </div>

                  <div className="ticket-actions">
                    <select
                      aria-label={`Status for ${ticket.title}`}
                      value={ticket.status}
                      onChange={(e) =>
                        void handleStatusChange(
                          ticket,
                          e.target.value as TicketStatus,
                        )
                      }
                    >
                      <option value="Open">Open</option>
                      <option value="InProgress">In Progress</option>
                      <option value="Resolved">Resolved</option>
                      <option value="Closed">Closed</option>
                    </select>

                    <button
                      className="delete-button"
                      aria-label={`Delete ${ticket.title}`}
                      onClick={() => void handleDelete(ticket.id)}
                    >
                      <Trash2 size={17} />
                    </button>
                  </div>
                </article>
              ))}
            </div>
          )}
        </div>

        <div className="panel create-panel">
          <h2>
            <Plus size={20} /> Create Ticket
          </h2>

          <form onSubmit={handleCreate}>
            <label htmlFor="title">Title *</label>

            <input
              id="title"
              value={title}
              onChange={(e) => setTitle(e.target.value)}
              maxLength={120}
              required
              placeholder="Enter ticket title"
            />

            <small>{title.length}/120 characters</small>

            <label htmlFor="description">Description</label>

            <textarea
              id="description"
              value={description}
              onChange={(e) => setDescription(e.target.value)}
              rows={5}
              placeholder="Describe the issue..."
            />

            <label htmlFor="priority">Priority</label>

            <select
              id="priority"
              value={priority}
              onChange={(e) => setPriority(e.target.value as TicketPriority)}
            >
              <option value="Low">Low</option>
              <option value="Medium">Medium</option>
              <option value="High">High</option>
              <option value="Critical">Critical</option>
            </select>

            <button className="submit-button" disabled={saving}>
              {saving ? "Creating..." : "Create Ticket"}
            </button>
          </form>
        </div>
      </section>
    </main>
  );
}

interface SummaryCardProps {
  label: string;
  value: number;
}

function SummaryCard({ label, value }: SummaryCardProps) {
  return (
    <div className="summary-card">
      <span>{label}</span>
      <strong>{value}</strong>
    </div>
  );
}

export default App;
