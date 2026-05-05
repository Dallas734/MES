import type { Edge } from "@xyflow/react";
import "./css/EdgeForm.css";
import type { UiEdgeData } from "./GraphEditor";

interface Props {
  selectedEdge: Edge<UiEdgeData> | null;
  onChange: (edgeId: string, field: "value" | "tolerance" | "min" | "max" | "active", value: number | boolean) => void;
}

export default function EdgeForm({ selectedEdge, onChange }: Props) {
  if (!selectedEdge || !selectedEdge.data) {
    return (
      <div className="edge-form">
        <h3>Поток</h3>
        <p>Выбери стрелку на графе.</p>
      </div>
    );
  }

  return (
    <div className="edge-form">
      <h3>{selectedEdge.data.flowId}</h3>
      <p>
        {selectedEdge.source} → {selectedEdge.target}
      </p>

      <label>
        Measured
        <input
          type="checkbox"
          checked={selectedEdge.data.active ?? true}
          onChange={(e) =>
            onChange(selectedEdge.id, "active", e.target.checked)
          }
        />
      </label>

      <label>
        Value
        <input
          type="number"
          disabled={!(selectedEdge.data.active ?? true)}
          value={selectedEdge.data.value}
          onChange={(e) =>
            onChange(selectedEdge.id, "value", Number(e.target.value))
          }
        />
      </label>

      <label>
        Tolerance
        <input
          type="number"
          step="0.01"
          disabled={!(selectedEdge.data.active ?? true)}
          value={selectedEdge.data.tolerance}
          onChange={(e) =>
            onChange(selectedEdge.id, "tolerance", Number(e.target.value))
          }
        />
      </label>

      <label>
        Min
        <input
          type="number"
          value={typeof selectedEdge.data.min === 'number' ? selectedEdge.data.min : 0}
          onChange={(e) =>
            onChange(selectedEdge.id, "min", Number(e.target.value))
          }
        />
      </label>

      <label>
        Max
        <input
          type="number"
          value={typeof selectedEdge.data.max === 'number' ? selectedEdge.data.max : 10000}
          onChange={(e) =>
            onChange(selectedEdge.id, "max", Number(e.target.value))
          }
        />
      </label>
    </div>
  );
}