import type { AlertColor } from "@mui/material";

export interface ProblemSummaryDto {
    id: number;
    n: number;
    m: number;
    p: number;
    createdAt: string;
    answer: number | null;
}

export interface ProblemDetailDto {
    id: number;
    n: number;
    m: number;
    p: number;
    matrix: number[][];
    createdAt: string;
    answer: number | null;
}

export type Snack = { severity: AlertColor; msg: string } | null;
