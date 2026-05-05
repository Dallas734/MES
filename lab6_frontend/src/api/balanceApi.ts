import axios from "axios";
import type { BalanceRequest, BalanceResponse } from "../types/flow";

const apiClient = axios.create({
  baseURL: '/api',
  headers: {
    'Content-Type': 'application/json',
  },
});

export const solveBalance = async (
  payload: BalanceRequest
): Promise<BalanceResponse> => {
  const res = await apiClient.post<BalanceResponse>(
    `/balance/solve`,
    payload
  );

  return res.data;
};