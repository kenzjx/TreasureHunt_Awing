import { useEffect, useMemo, useState, type Dispatch, type SetStateAction } from "react";
import reactLogo from "./assets/react.svg";
import viteLogo from "/vite.svg";
import "./App.css";
import type { ProblemDetailDto, ProblemSummaryDto, Snack } from "./type";
import RefreshIcon from "@mui/icons-material/Refresh";
import {
  Alert,
  AppBar,
  Box,
  Button,
  Container,
  Dialog,
  DialogActions,
  DialogContent,
  DialogTitle,
  Grid,
  IconButton,
  Paper,
  Snackbar,
  Stack,
  Table,
  TableBody,
  TableCell,
  TableHead,
  TableRow,
  TextField,
  Toolbar,
  Typography,
} from "@mui/material";

const API_BASE = "http://localhost:5000";

function App() {
  // const [count, setCount] = useState(0)

  const [problems, setProblems] = useState<ProblemSummaryDto[]>([]);
  const [snack, setSnack] = useState<Snack>(null);
  const [loading, setLoading] = useState(false);
  const [matrix, setMatrix] = useState<number[][]>(() =>
    Array.from({ length: 3 }, () => Array(3).fill(1))
  );
  const [n, setN] = useState<number>(3);
  const [m, setM] = useState<number>(3);
  const [p, setP] = useState<number>(3);
  const [view, setView] = useState<ProblemDetailDto | null>(null);


  // load trang khi component mount
  useEffect(() => { void loadTresureHunts(); }, []);
  const validation = useMemo(() => {
    const errs: string[] = [];
    if (!(Number.isFinite(n) && n >= 1 && n <= 500))
      errs.push("n trong khoảng [1, 500]");
    if (!(Number.isFinite(m) && m >= 1 && m <= 500))
      errs.push("m trong khoảng [1, 500]");
    if (
      !(
        Number.isFinite(p) &&
        p >= 1 &&
        p <= (Number.isFinite(n) && Number.isFinite(m) ? n * m : Infinity)
      )
    )
      errs.push("p phải nằm trong khoảng [1, n*m]");


    let countP = 0;
    if (errs.length === 0) {
      for (let i = 0; i < n; i++) {
        for (let j = 0; j < m; j++) {
          const v = matrix[i]?.[j];
          if (!(Number.isInteger(v) && v >= 1 && v <= p)) {
            errs.push(`ô (${i + 1},${j + 1}) phải có gia trị từ [1, ${p}]`);
            i = n;
            break;
          }
          if (v === p) countP++;
        }
      }
      if (countP !== 1) errs.push("Ma trận có 1 ô bằng p");
    }
    return errs;
  }, [n, m, p, matrix]);

  async function loadTresureHunts() {
    try {
      const res = await fetch(`${API_BASE}/api/problems`);
      const data: ProblemSummaryDto[] = await res.json();
      setProblems(data);
    } catch (e) {
      setSnack({ severity: "error", msg: "Error load data!" });
    } finally {
      setLoading(false);
    }
  }

  async function saveAndSolve() {
    if (validation.length) {
      setSnack({ severity: "error", msg: validation[0] });
      return;
    }

    try {
      const res = await fetch(`${API_BASE}/api/problems`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify({ n, m, p, matrix }),
      });
      if (!res.ok) {
        const txt = await res.text();
        throw new Error(txt);
      }

      await loadTresureHunts();

      setSnack({ severity: "success", msg: "saved" });
    } catch (e: any) {
      setSnack({ severity: "error", msg: e.message ?? "Error load data!" });
    }
  }

   async function openDetail(id: number) {
    try {
      const res = await fetch(`${API_BASE}/api/problems/${id}`);
      if (!res.ok) throw new Error('Not found');
      const data: ProblemDetailDto = await res.json();
      setView(data);
    } catch (e) {
      setSnack({ severity: 'error', msg: 'Failed to open item' });
    }
  }

    async function reSolve(id: number) {
    setLoading(true);
    try {
      const res = await fetch(`${API_BASE}/api/problems/${id}/solve`, { method: 'POST' });
      // if (!res.ok) throw new Error('Failed');
      await loadTresureHunts();
       if (!res.ok) {
        const txt = await res.text();
        throw new Error(txt);
      }
      // setSnack({ severity: 'success', msg: 'Re-solved!' });
    } catch (e : any) {
      setSnack({ severity: 'error', msg: e.message ?? 'Re-solve failed' });
    } finally { setLoading(false); }
  }

  const numberField = (
    label: string,
    val: number,
    set: (v: number) => void
  ) => (
    <TextField
      fullWidth
      label={label}
      type="number"
      value={Number.isNaN(val) ? "" : val}
      onChange={(e) => {
        const raw = e.target.value;
        const v = raw === "" ? NaN : Number(raw);
        set(v);
      }}
      inputProps={{ min: 1 }}
    />
  );

  return (
    <Box sx={{ minHeight: "100vh", display: "flex", flexDirection: "column " }}>
      <AppBar position="static">
        <Toolbar>
          <Typography variant="h6" sx={{ flexGrow: 1 }}>
            Treasure Hunt
          </Typography>
          <IconButton
            color="inherit"
            onClick={loadTresureHunts}
            disabled={loading}
          >
            <RefreshIcon />
          </IconButton>
        </Toolbar>
      </AppBar>

      <Box
        component="main"
        sx={{ flexGrow: 1, py: 3, bgcolor: "background.default" }}
      >
        <Container maxWidth={false} sx={{ px: { xs: 2, sm: 3, md: 4 } }}>
          <Paper sx={{ p: 2, mb: 3 }} elevation={3}>
            <Typography variant="h6" gutterBottom>
              Input
            </Typography>
            <Grid container spacing={2}>
              <Grid item xs={12} sm={4}>
                {numberField("n (rows)", n, setN)}
              </Grid>
              <Grid item xs={12} sm={4}>
                {numberField("m (cols)", m, setM)}
              </Grid>
              <Grid item xs={12} sm={4}>
                {numberField("p", p, setP)}
              </Grid>
            </Grid>

            <Box sx={{ mt: 2 }}>
              <Typography variant="subtitle1" gutterBottom>
                Matrix (values 1..{p})
              </Typography>
              <Box
                sx={{
                  display: "grid",
                  gridTemplateColumns: {
                    xs: `repeat(${Math.min(m, 3)}, minmax(64px, 1fr))`,
                    sm: `repeat(${Math.min(m, 6)}, minmax(64px, 1fr))`,
                    md: `repeat(${Math.min(m, 10)}, minmax(64px, 1fr))`,
                    lg: `repeat(${m}, minmax(64px, 1fr))`,
                  },
                  gap: 1,
                  overflowX: "auto",
                }}
              >
                {Array.from({ length: n }).flatMap((_, i) =>
                  Array.from({ length: m }).map((_, j) => (
                    <TextField
                      key={`${i}-${j}`}
                      size="small"
                      type="number"
                      value={
                        Number.isNaN(matrix[i]?.[j]) ? "" : matrix[i]?.[j] ?? ""
                      }
                      inputProps={{ min: 1, max: p }}
                      onChange={(e) => {
                        const raw = e.target.value;
                        const v = raw === "" ? NaN : Number(raw);
                        setMatrix((prev) => {
                          const next = prev.map((r) => r.slice());
                          if (!next[i]) next[i] = [] as number[];
                          next[i][j] = v;
                          return next;
                        });
                      }}
                    />
                  ))
                )}
              </Box>
              {validation.length > 0 && (
                <Alert severity="warning" sx={{ mt: 2 }}>
                  {validation[0]}
                </Alert>
              )}
              <Stack direction="row" spacing={2} sx={{ mt: 2 }}>
                <Button
                  variant="contained"
                  disabled={validation.length > 0}
                  onClick={saveAndSolve}
                >
                  Save
                </Button>
              </Stack>
            </Box>
          </Paper>

          <Paper sx={{ p: 2, mb: 4 }} elevation={3}>
            <Typography variant="h6" gutterBottom>
              Saved Problems
            </Typography>
            <Table size="small">
              <TableHead>
                <TableRow>
                  <TableCell>ID</TableCell>
                  <TableCell>n</TableCell>
                  <TableCell>m</TableCell>
                  <TableCell>p</TableCell>
                  <TableCell>Created</TableCell>
                  <TableCell>Answer</TableCell>
                  <TableCell>Actions</TableCell>
                </TableRow>
              </TableHead>
              <TableBody>
                {problems.map((row) => (
                  <TableRow key={row.id} hover>
                    <TableCell>{row.id}</TableCell>
                    <TableCell>{row.n}</TableCell>
                    <TableCell>{row.m}</TableCell>
                    <TableCell>{row.p}</TableCell>
                    <TableCell>
                      {new Date(row.createdAt).toLocaleString()}
                    </TableCell>
                    <TableCell>
                      {row.answer != null ? row.answer.toFixed(5) : "-"}
                    </TableCell>
                    <TableCell >
                      <Stack direction="row" spacing={1}>
                        <Button size="small" onClick={() => openDetail(row.id)}>
                          Open
                        </Button>
                        <Button size="small" onClick={() => reSolve(row.id)}>
                          Re-solve
                        </Button>
                      </Stack>
                    </TableCell>
                  </TableRow>
                ))}
              </TableBody>
            </Table>
          </Paper>
        </Container>
      </Box>
       <Box component="footer" sx={{ py: 1, textAlign: 'center' }}>
        <Typography variant="caption" color="text.secondary">© Treasure Hunt</Typography>
      </Box>
      
      <Dialog open={!!view} onClose={() => setView(null)} maxWidth="md" fullWidth>
        <DialogTitle>Problem #{view?.id}</DialogTitle>
        <DialogContent dividers>
          {view && (
            <>
              <Typography gutterBottom>n={view.n}, m={view.m}, p={view.p}</Typography>
              <Typography gutterBottom>Answer: {view.answer != null ? view.answer.toFixed(5) : '—'}</Typography>
              <Box sx={{ display: 'grid', gridTemplateColumns: `repeat(${view.m}, minmax(40px, 1fr))`, gap: 0.5, mt: 2 }}>
                {view.matrix.map((row, i) => row.map((v, j) => (
                  <Box key={`${i}-${j}`} sx={{ border: '1px solid #ddd', p: 1, textAlign: 'center' }}>{v}</Box>
                )))}
              </Box>
            </>
          )}
        </DialogContent>
        <DialogActions>
          <Button onClick={() => setView(null)}>Close</Button>
        </DialogActions>
      </Dialog>
          <Snackbar open={!!snack} autoHideDuration={3000} onClose={() => setSnack(null)}>
        {snack && <Alert onClose={() => setSnack(null)} severity={snack.severity} sx={{ width: '100%' }}>{snack.msg}</Alert>}
      </Snackbar>
    </Box>
  );
}

export default App;
