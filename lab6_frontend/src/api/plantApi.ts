import axios from "axios";

const apiClient = axios.create({
  baseURL: '/api/plants',
  headers: {
    'Content-Type': 'application/json',
  },
});

export interface PlantListItem {
  id: string;
  name: string;
}

export interface PlantNode {
  id: string;
  label: string;
  type: "source" | "balance" | "sink";
  x: number;
  y: number;
}

export interface PlantFlow {
  id: string;
  from: string;
  to: string;
  min?: number;
  max?: number;
  defaultTolerance: number;
}

export interface PlantModelResponse {
  plantId: string;
  name: string;
  nodes: PlantNode[];
  flows: PlantFlow[];
}

export interface PeriodDto {
  id: string;
  name: string;
  startedAt: string;
  endedAt: string;
}

export interface FlowMeasurement {
  flowId: string;
  value: number;
  tolerance: number;
  active: boolean;
  min?: number;
  max?: number;
}

export interface PeriodDataResponse {
  periodId: string;
  measurements: FlowMeasurement[];
}

export interface SolveResponseFlow {
  id: string;
  from: string;
  to: string;
  value: number;
  tolerance: number;
  min?: number;
  max?: number;
  active: boolean;
}

export interface grossErrorScenarioDto {
    flowId: string;
    flowIndex: number;
    glr: number;
}

export interface grossErrorDetectionResult {
    errorFound: boolean;
    flowId?: string;
    flowIndex?: number;
    glrMax: number;
    chiSquareLimit: number;
    errorFlowIds: string[];
    scenarios: grossErrorScenarioDto[];
}

export interface BalanceResponse {
    balancedFlows: SolveResponseFlow[];
    status: string;
    globalTestStatistic: number;
    globalTestLimit: number;
    globalTestNormalized: number;
    grossErrorDetection?: grossErrorDetectionResult; 
}

export const getPlantModel = async (plantId: string) => {
  const res = await apiClient.get<PlantModelResponse>(`${plantId}/model`);
  return res.data;
};

export const getPeriods = async (plantId: string) => {
  const res = await apiClient.get<PeriodDto[]>(`${plantId}/periods`);
  return res.data;
};

export const getPeriodData = async (plantId: string, periodId: string) => {
  const res = await apiClient.get<PeriodDataResponse>(`${plantId}/periods/${periodId}`);
  return res.data;
};

export const updateMeasurements = async (
  plantId: string,
  periodId: string,
  measurements: FlowMeasurement[]
) => {
  const res = await apiClient.put<PeriodDataResponse>(
    `${plantId}/periods/${periodId}/measurements`,
    { measurements }
  );
  console.log("API response:", res.data);
  return res.data;
};

export const solvePeriodBalance = async (plantId: string, periodId: string) => {
  const res = await apiClient.post<BalanceResponse>(
    `${plantId}/periods/${periodId}/solve`
  );
  return res.data;
};

export const getPlants = async (): Promise<PlantListItem[]> => {
  const res = await apiClient.get<PlantListItem[]>(``);
  return res.data;
};

