import api from "../api/axiosInstance";

import type {
  Ticket,
  CreateTicketRequest,
  UpdateTicketRequest,
  TicketListResponse,
  TicketSummary,
  TicketQueryParams,
} from "../models/ticket";

export const ticketService = {
  async getTickets(params: TicketQueryParams): Promise<TicketListResponse> {
    const response = await api.get<TicketListResponse>("/tickets", { params });
    return response.data;
  },

  async getTicket(id: number): Promise<Ticket> {
    const response = await api.get<Ticket>(`/tickets/${id}`);
    return response.data;
  },

  async createTicket(data: CreateTicketRequest): Promise<Ticket> {
    const response = await api.post<Ticket>("/tickets", data);
    return response.data;
  },

  async updateTicket(id: number, data: UpdateTicketRequest): Promise<Ticket> {
    const response = await api.put<Ticket>(`/tickets/${id}`, data);
    return response.data;
  },

  async deleteTicket(id: number): Promise<void> {
    await api.delete(`/tickets/${id}`);
  },

  async getSummary(): Promise<TicketSummary> {
    const response = await api.get<TicketSummary>("/tickets/summary");
    return response.data;
  },
};
