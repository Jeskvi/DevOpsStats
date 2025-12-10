import { useEffect, useState } from "react";
import { Line } from "react-chartjs-2";
import {
  Chart as ChartJS,
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Tooltip,
  Legend
} from "chart.js";

ChartJS.register(
  CategoryScale,
  LinearScale,
  PointElement,
  LineElement,
  Tooltip,
  Legend
);

export default function StatsChart() {
  const [stats, setStats] = useState([]);

  useEffect(() => {
    async function load() {
      try {
        const response = await fetch("https://localhost:7156/api/statistics");
        const data = await response.json();
        setStats(data);
      } catch (e) {
        console.error(e);
      }
    }

    load();
  }, []);

  if (!stats.length)
    return <div className="loading">Loading statistics...</div>;

  // Build chart arrays
  const labels = stats.map(s => {
  const d = new Date(s.timestamp);
  const day = String(d.getDate()).padStart(2, '0');
  const month = String(d.getMonth() + 1).padStart(2, '0');
  const hour = String(d.getHours()).padStart(2, '0');
  const minute = String(d.getMinutes()).padStart(2, '0');
  
  return `${day}/${month} ${hour}:${minute}`;
});

  const featureCounts = stats.map(s => s.featureCount);
  const bugCounts = stats.map(s => s.bugCount);

  const data = {
    labels,
    datasets: [
      {
        label: "Features",
        data: featureCounts,
        borderColor: "#005EB8",
        backgroundColor: "#005EB8",
        
        tension: 0.3
      },
      {
        label: "Bugs",
        data: bugCounts,
        borderColor: "#FF0000", 
        backgroundColor: "#FF0000",
      
        tension: 0.3
      }
    ]
  };

  return <Line data={data} />;
}
