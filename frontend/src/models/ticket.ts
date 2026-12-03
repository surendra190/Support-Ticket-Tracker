export type TicketStatus = "Open" | "InProgress" | "Resolved" | "Closed";

export type TicketPriority = "Low" | "Medium" | "High" | "Critical";

export interface Ticket {
  id: number;
  title: string;
  description: string;
  status: TicketStatus;
  priority: TicketPriority;
  createdAt: string;
  updatedAt: string;
}

export interface CreateTicketRequest {
  title: string;
  description: string;
  priority: TicketPriority;
}

export interface UpdateTicketRequest {
  title: string;
  description: string;
  status: TicketStatus;
  priority: TicketPriority;
}

export interface TicketListResponse {
  items: Ticket[];
  totalCount: number;
  page: number;
  pageSize: number;
}

export interface TicketSummary {
  totalTickets: number;
  byStatus: Record<TicketStatus, number>;
  byPriority: Record<TicketPriority, number>;
}

export interface TicketQueryParams {
  status?: TicketStatus;
  search?: string;
  page?: number;
  pageSize?: number;
}
