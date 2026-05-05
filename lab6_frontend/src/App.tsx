import { useEffect, useState } from "react";
import type { Edge, Node } from "@xyflow/react";
import "./App.css";
import GraphEditor, {
  type UiEdgeData,
  type UiNodeData,
} from "./components/GraphEditor";
import EdgeForm from "./components/EdgeForm";
import type { NodeType } from "./types/flow";
import {
  getPlantModel,
  getPlants,
  getPeriodData,
  getPeriods,
  solvePeriodBalance,
  updateMeasurements,
  type BalanceResponse,
  type FlowMeasurement,
  type PeriodDto,
  type PlantFlow,
  type PlantListItem,
} from "./api/plantApi";

function buildEdgesFromModel(
  flows: PlantFlow[],
  measurements: FlowMeasurement[]
): Edge<UiEdgeData>[] {
  return flows.map((flow) => {
    const measurement = measurements.find((m) => m.flowId === flow.id);
    const value = measurement?.value ?? 0;
    const tolerance = measurement?.tolerance ?? flow.defaultTolerance;

    return {
      id: flow.id,
      source: flow.from,
      target: flow.to,
      label: flow.id,
      data: {
        flowId: flow.id,
        value: value,
        tolerance: tolerance,
        min: value - tolerance,
        max: value + tolerance,
        active: measurement?.active ?? true,
      },
    };
  });
}

function sortFlowsByIdAsc<T extends { id: string }>(flows: T[]): T[] {
  const getNumericPart = (id: string) => {
    const match = id.match(/\d+/);
    return match ? Number(match[0]) : Number.MAX_SAFE_INTEGER;
  };

  return [...flows].sort((a, b) => {
    const aPrefix = a.id.replace(/\d+/g, "");
    const bPrefix = b.id.replace(/\d+/g, "");

    if (aPrefix !== bPrefix) {
      return aPrefix.localeCompare(bPrefix);
    }

    return getNumericPart(a.id) - getNumericPart(b.id);
  });
}

function App() {
  const [plants, setPlants] = useState<PlantListItem[]>([]);
  const [selectedPlantId, setSelectedPlantId] = useState<string>("");

  const [periods, setPeriods] = useState<PeriodDto[]>([]);
  const [selectedPeriodId, setSelectedPeriodId] = useState<string>("");

  const [plantFlows, setPlantFlows] = useState<PlantFlow[]>([]);
  const [nodes, setNodes] = useState<Node<UiNodeData>[]>([]);
  const [edges, setEdges] = useState<Edge<UiEdgeData>[]>([]);

  const [selectedEdge, setSelectedEdge] = useState<Edge<UiEdgeData> | null>(null);
  const [selectedNode, setSelectedNode] = useState<Node<UiNodeData> | null>(null);

  const [result, setResult] = useState<BalanceResponse | null>(null);
  const [loading, setLoading] = useState(false);
  const [initialLoading, setInitialLoading] = useState(true);

  const updateEdgeField = (
    edgeId: string,
    field: "value" | "tolerance" | "min" | "max" | "active",
    value: number | boolean
  ) => {
    const updated = edges.map((e) => {
      if (e.id === edgeId && e.data) {
        const newData = { ...e.data, [field]: value };
        
        // When value or tolerance changes, recalculate min and max
        if (field === "value" || field === "tolerance") {
          const val = field === "value" ? (value as number) : newData.value;
          const tol = field === "tolerance" ? (value as number) : newData.tolerance;
          
          newData.min = val - tol;
          newData.max = val + tol;
        }
        
        return {
          ...e,
          data: newData,
        };
      }
      return e;
    });

    setEdges(updated);
    setSelectedEdge(updated.find((e) => e.id === edgeId) ?? null);
    setResult(null);
  };

  const handleEdgeSelect = (edge: Edge<UiEdgeData> | null) => {
    setSelectedEdge(edge);
    setSelectedNode(null);
  };

  const handleNodeSelect = (node: Node<UiNodeData> | null) => {
    setSelectedNode(node);
    setSelectedEdge(null);
  };

  const updateNodeType = (nodeId: string, nodeType: NodeType) => {
    const updated = nodes.map((node) =>
      node.id === nodeId
        ? { ...node, data: { ...node.data, nodeType } }
        : node
    );

    setNodes(updated);
    setSelectedNode(updated.find((node) => node.id === nodeId) ?? null);
    setResult(null);
  };

  const saveCurrentMeasurements = async () => {
    if (!selectedPlantId || !selectedPeriodId) return;

    const measurements: FlowMeasurement[] = edges.map((e) => ({
      flowId: e.id,
      value: e.data?.value ?? 0,
      tolerance: e.data?.tolerance ?? 0.1,
      active: e.data?.active ?? true,
      min: e.data?.min,
      max: e.data?.max,
    }));

    console.log("Saving measurements:", measurements);

    await updateMeasurements(selectedPlantId, selectedPeriodId, measurements);
  };

  const solve = async () => {
    if (!selectedPlantId || !selectedPeriodId) return;

    setLoading(true);
    try {
      await saveCurrentMeasurements();
      const response = await solvePeriodBalance(selectedPlantId, selectedPeriodId);
      console.log("SOLVE RESPONSE:", response);
      setResult(response);
    } finally {
      setLoading(false);
    }
  };

  useEffect(() => {
    const loadPlants = async () => {
      setInitialLoading(true);
      try {
        const plantsData = await getPlants();
        console.log("PLANTS RESPONSE:", plantsData);
        setPlants(plantsData);

        if (plantsData.length > 0) {
          setSelectedPlantId(plantsData[0].id);
        }
      } finally {
        setInitialLoading(false);
      }
    };

    loadPlants();
  }, []);

  useEffect(() => {
    if (!selectedPlantId) return;

    const loadPlant = async () => {
      setLoading(true);
      try {
        setSelectedNode(null);
        setSelectedEdge(null);
        setResult(null);
        setEdges([]);
        setPeriods([]);
        setSelectedPeriodId("");

        const model = await getPlantModel(selectedPlantId);

        setNodes(
          model.nodes.map((n) => ({
            id: n.id,
            type: "sideNode",
            position: { x: n.x, y: n.y },
            data: { label: n.label, nodeType: n.type },
          }))
        );

        setPlantFlows(model.flows);

        const periodsData = await getPeriods(selectedPlantId);
        setPeriods(periodsData);

        if (periodsData.length > 0) {
          setSelectedPeriodId(periodsData[0].id);
        }
      } finally {
        setLoading(false);
      }
    };

    loadPlant();
  }, [selectedPlantId]);

  useEffect(() => {
    if (!selectedPlantId || !selectedPeriodId || plantFlows.length === 0) return;

    const loadPeriod = async () => {
      setLoading(true);
      try {
        setSelectedNode(null);
        setSelectedEdge(null);
        setResult(null);

        const period = await getPeriodData(selectedPlantId, selectedPeriodId);
        setEdges(buildEdgesFromModel(plantFlows, period.measurements));
      } finally {
        setLoading(false);
      }
    };

    loadPeriod();
  }, [selectedPlantId, selectedPeriodId, plantFlows]);

  useEffect(() => {
    if (!selectedNode) return;
    const next = nodes.find((node) => node.id === selectedNode.id) ?? null;
    if (next !== selectedNode) {
      setSelectedNode(next);
    }
  }, [nodes, selectedNode]);

  useEffect(() => {
    if (!selectedEdge) return;
    const next = edges.find((edge) => edge.id === selectedEdge.id) ?? null;
    if (next !== selectedEdge) {
      setSelectedEdge(next);
    }
  }, [edges, selectedEdge]);

  if (initialLoading) {
    return (
      <div className="app-shell">
        <div className="selection-card">Загрузка заводов...</div>
      </div>
    );
  }

const gtPassed =
  typeof result?.globalTestNormalized === "number"
    ? result.globalTestNormalized <= 1
    : null;

const grossErrorFound = result?.grossErrorDetection?.errorFound === true;
const errorFlows = result?.grossErrorDetection?.errorFlowIds ?? [];
// const mainErrorFlow = result?.grossErrorDetection?.flowId ?? null;

const balanceOk =
  result?.status === "optimal" &&
  gtPassed === true &&
  !grossErrorFound;

const overallStatusText =
  !result
    ? ""
    : result.status === "infeasible"
    ? grossErrorFound
      ? `Баланс не сведен. GLR нашел ошибку: ${errorFlows.join(", ")}`
      : "Баланс не сведен"
    : grossErrorFound
    ? `Баланс не принят. Найдена грубая ошибка: ${errorFlows.join(", ")}`
    : gtPassed === false
    ? "Баланс не принят. Глобальный тест не пройден"
    : "Баланс сведен, глобальный тест пройден, грубых ошибок нет";

const overallStatusClass =
  !result
    ? ""
    : balanceOk
    ? "status-ok"
    : "status-error";

  return (
    <div className="app-shell">
      <header className="app-header">
        <h1>⚖️ Balance Solver</h1>

        <div className="header-filters">
          <div className="selection-card compact-card">
            <h3>Plant</h3>
            <select
              value={selectedPlantId}
              onChange={(e) => setSelectedPlantId(e.target.value)}
            >
              {plants.map((plant) => (
                <option key={plant.id} value={plant.id}>
                  {plant.name}
                </option>
              ))}
            </select>
          </div>

          <div className="selection-card compact-card">
            <h3>Period</h3>
            <select
              value={selectedPeriodId}
              onChange={(e) => setSelectedPeriodId(e.target.value)}
              disabled={!selectedPlantId || periods.length === 0}
            >
              {periods.length === 0 ? (
                <option value="">Нет периодов</option>
              ) : (
                periods.map((p) => (
                  <option key={p.id} value={p.id}>
                    {p.name}
                  </option>
                ))
              )}
            </select>
          </div>
        </div>
      </header>

      <main className="app-grid">
        <section className="graph-panel">
          <GraphEditor
            nodes={nodes}
            edges={edges}
            setNodes={setNodes}
            setEdges={setEdges}
            onNodeSelect={handleNodeSelect}
            onEdgeSelect={handleEdgeSelect}
            onPaneClick={() => {
              setSelectedNode(null);
              setSelectedEdge(null);
            }}
          />
        </section>

        <aside className="side-panel">
          <div className="selection-box">
            {selectedNode ? (
              <div className="selection-card">
                <h3>Node: {selectedNode.data.label}</h3>
                <p>ID: {selectedNode.id}</p>

                <label>
                  Node type
                  <select
                    value={selectedNode.data.nodeType}
                    onChange={(e) =>
                      updateNodeType(selectedNode.id, e.target.value as NodeType)
                    }
                  >
                    <option value="source">Source</option>
                    <option value="balance">Balance</option>
                    <option value="sink">Sink</option>
                  </select>
                </label>
              </div>
            ) : selectedEdge ? (
              <div className="selection-card">
                <EdgeForm selectedEdge={selectedEdge} onChange={updateEdgeField} />
              </div>
            ) : (
              <div className="selection-card empty-selection">
                <h3>Выберите узел или поток</h3>
                <p>Кликните по элементу на графе для редактирования.</p>
              </div>
            )}
          </div>

          <div className="solver-box">
            <h3>Flows</h3>

            {edges.length > 0 ? (
              <ul className="flow-list">
                {edges.map((edge) => (
                  <li key={edge.id} className="flow-item">
                    <div className="flow-label">
                      {edge.id}: {edge.source} → {edge.target}
                    </div>
                    <div className="flow-values">
                      <span>Value: {edge.data?.value ?? 0}</span>
                      <span className="flow-tolerance">
                        Tol: {edge.data?.tolerance ?? 0.1}
                      </span>
                    </div>
                  </li>
                ))}
              </ul>
            ) : (
              <p className="hint-text">Нет потоков для выбранного завода/периода.</p>
            )}

            <button
              className="primary-btn full-width"
              onClick={solve}
              disabled={loading || !selectedPlantId || !selectedPeriodId}
            >
              {loading ? "Solving..." : "Solve Balance"}
            </button>
          </div>

          {result && (
            <div className="result-box">
              <h3>Result</h3>

              <div className={`result-summary ${overallStatusClass}`}>
                {overallStatusText}
              </div>

              <div className="result-row">
                <span>Сведение баланса</span>
                <strong>{balanceOk ? "Успешно" : "Ошибка"}</strong>
              </div>

              <div className="result-row">
                <span>GT test</span>
                <strong>
                  {gtPassed === null ? "-" : gtPassed ? "Пройден" : "Не пройден"}
                </strong>
              </div>

              <div className="result-row">
                <span>GT original</span>
                <strong>
                  {typeof result.globalTestStatistic === "number"
                    ? result.globalTestStatistic.toFixed(5)
                    : "-"}
                </strong>
              </div>

              <div className="result-row">
                <span>GT limit</span>
                <strong>
                  {typeof result.globalTestLimit === "number"
                    ? result.globalTestLimit.toFixed(5)
                    : "-"}
                </strong>
              </div>

              <div className="result-row">
                <span>GT normalized</span>
                <strong>
                  {typeof result.globalTestNormalized === "number"
                    ? result.globalTestNormalized.toFixed(5)
                    : "-"}
                </strong>
              </div>

              <div className="result-row">
                <span>Грубая ошибка</span>
                <strong>{grossErrorFound ? "Найдена" : "Не найдена"}</strong>
              </div>

              <div className="result-row">
                <span>Поток ошибки</span>
                <strong>
                  {grossErrorFound
                    ? result.grossErrorDetection?.errorFlowIds?.join(", ") ?? "-"
                    : "-"}
                </strong>
              </div>

              <div className="result-row">
                <span>Наибольшая вероятность ошибки ошибки</span>
                <strong>
                  {grossErrorFound
                    ? result.grossErrorDetection?.flowId ?? "-"
                    : "-"}
                </strong>
              </div>

              <div className="result-row">
                <span>GLR max</span>
                <strong>
                  {typeof result.grossErrorDetection?.glrMax === "number"
                    ? result.grossErrorDetection.glrMax.toFixed(5)
                    : "-"}
                </strong>
              </div>

              <div className="result-row">
                <span>χ² limit</span>
                <strong>
                  {typeof result.grossErrorDetection?.chiSquareLimit === "number"
                    ? result.grossErrorDetection.chiSquareLimit.toFixed(5)
                    : "-"}
                </strong>
              </div>

              <div className="result-flows-title">Balanced flows</div>

              {sortFlowsByIdAsc(result.balancedFlows).map((f) => (
                <div key={f.id} className="result-row">
                  <span>{f.id}</span>
                  <strong>{f.value.toFixed(4)}</strong>
                </div>
              ))}
            </div>
          )}
        </aside>
      </main>
    </div>
  );
}

export default App;