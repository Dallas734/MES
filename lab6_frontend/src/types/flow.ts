export type NodeType = "source" | "balance" | "sink";

export interface SolverNode {
  id: string;
  type: NodeType;
}

export type Node = SolverNode;

export interface Flow {
  id: string;
  from: string;
  to: string;
  value: number;
  tolerance: number;
  min?: number;
  max?: number;
  active: boolean;
}

export interface BalanceRequest {
  flows: Flow[];
  balanceNodes: string[];
}

export interface BalanceResponse {
  balancedFlows: Flow[];
  status: string;
}