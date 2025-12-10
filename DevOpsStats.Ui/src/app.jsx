import StatsChart from './statsChart.jsx'

export default function App() {
  return (
    <div className="container">
      <h1>Radiometer DevOps Statistics</h1>
      <div className="chart-wrapper">
        <StatsChart />
      </div>
    </div>
  )
}
