import { useCallback, useMemo, type MouseEvent } from "react";
import {
  ReactFlow,
  Background,
  Controls,
  MiniMap,
  Handle,
  MarkerType,
  Position,
  addEdge,
  applyEdgeChanges,
  applyNodeChanges,
} from "@xyflow/react";
import type {
  Connection,
  Edge,
  EdgeChange,
  Node,
  NodeChange,
  NodeProps,
} from "@xyflow/react";
import "@xyflow/react/dist/style.css";
import "./css/GraphEditor.css";
import type { NodeType } from "../types/flow";

export interface UiNodeData extends Record<string, unknown> {
  label: string;
  nodeType: NodeType;
}

export interface UiEdgeData extends Record<string, unknown> {
  flowId: string;
  value: number;
  tolerance: number;
  min?: number;
  max?: number;
  active: boolean;
}

function SideHandleNode({ data }: NodeProps<Node<UiNodeData>>) {
  return (
    <div className="side-handle-node">
      <Handle type="target" position={Position.Top} id="target-top" />
      <Handle type="target" position={Position.Left} id="target-left" />
      <div className="node-label">
        <span>{data.label}</span>
      </div>
      <Handle type="target" position={Position.Right} id="target-right" />
      <Handle type="target" position={Position.Bottom} id="target-bottom" />
      <Handle type="source" position={Position.Top} id="source-top" />
      <Handle type="source" position={Position.Left} id="source-left" />
      <Handle type="source" position={Position.Right} id="source-right" />
      <Handle type="source" position={Position.Bottom} id="source-bottom" />
    </div>
  );
}

interface Props {
  nodes: Node<UiNodeData>[];
  edges: Edge<UiEdgeData>[];
  setNodes: React.Dispatch<React.SetStateAction<Node<UiNodeData>[]>>;
  setEdges: React.Dispatch<React.SetStateAction<Edge<UiEdgeData>[]>>;
  onNodeSelect: (node: Node<UiNodeData> | null) => void;
  onEdgeSelect: (edge: Edge<UiEdgeData> | null) => void;
  onPaneClick?: () => void;
}

export default function GraphEditor({
  nodes,
  edges,
  setNodes,
  setEdges,
  onNodeSelect,
  onEdgeSelect,
  onPaneClick,
}: Props) {
  const nodeTypes = useMemo(
    () => ({ sideNode: SideHandleNode }),
    []
  );
  const onNodesChange = useCallback(
    (changes: NodeChange[]) => {
      setNodes((prev) => applyNodeChanges(changes, prev) as Node<UiNodeData>[]);
    },
    [setNodes]
  );

  const onEdgesChange = useCallback(
    (changes: EdgeChange[]) => {
      setEdges((prev) => applyEdgeChanges(changes, prev) as Edge<UiEdgeData>[]);
    },
    [setEdges]
  );

  const onConnect = useCallback(
    (params: Connection) => {
      if (!params.source || !params.target) return;

      setEdges((prev) => {
        const nextIndex = prev.length + 1;
        const newEdge: Edge<UiEdgeData> = {
          id: `F${nextIndex}`,
          source: params.source!,
          target: params.target!,
          sourceHandle: params.sourceHandle ?? undefined,
          targetHandle: params.targetHandle ?? undefined,
          label: `F${nextIndex}`,
          markerEnd: { type: MarkerType.ArrowClosed },
          data: {
            flowId: `F${nextIndex}`,
            value: 0,
            tolerance: 0.1,
            active: true,
          },
        };

        return addEdge(newEdge, prev);
      });
    },
    [setEdges]
  );

  const styledNodes = useMemo(
    () =>
      nodes.map((node) => {
        const type = node.data.nodeType;

        const background =
          type === "source"
            ? "#dbeafe"
            : type === "sink"
            ? "#fee2e2"
            : "#dcfce7";

        const border =
          type === "source"
            ? "#2563eb"
            : type === "sink"
            ? "#dc2626"
            : "#16a34a";

        return {
          ...node,
          style: {
            background,
            border: `2px solid ${border}`,
            borderRadius: 12,
            padding: 10,
            minWidth: 160,
            textAlign: "center" as const,
            fontWeight: 600,
          },
        };
      }),
    [nodes]
  );

  return (
    <div className="graph-editor">
      <ReactFlow
        nodes={styledNodes}
        edges={edges}
        nodeTypes={nodeTypes}
        nodesConnectable={true}
        edgesReconnectable={true}
        onNodesChange={onNodesChange}
        onEdgesChange={onEdgesChange}
        onConnect={onConnect}
        onNodeClick={(_: MouseEvent, node: Node<UiNodeData>) => onNodeSelect(node)}
        onEdgeClick={(_: MouseEvent, edge: Edge<UiEdgeData>) => onEdgeSelect(edge)}
        onPaneClick={onPaneClick}
        fitView
      >
        <MiniMap />
        <Controls />
        <Background />
      </ReactFlow>
    </div>
  );
}