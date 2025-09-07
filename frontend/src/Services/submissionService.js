// import React, { useEffect, useState } from "react";
// import { getSubmissions } from "../Services/submissionService";

// export default function SubmissionList() {
//   const [subs, setSubs] = useState([]);

//   useEffect(() => {
//     load();
//   }, []);

//   async function load() {
//     const data = await getSubmissions();
//     setSubs(data);
//   }

//   return (
//     <div>
//       <h2>Submissions</h2>
//       <ul>
//         {subs.map((s) => (
//           <li key={s.submissionID}>
//             Assignment {s.assignmentID} by User {s.userId} — Grade: {s.grade ?? "Pending"}
//           </li>
//         ))}
//       </ul>
//     </div>
//   );
// }


import http from "./http";

export async function getSubmissions() {
  const { data } = await http.get("/Submissions");
  return data;
}

export async function getSubmission(id) {
  const { data } = await http.get(`/Submissions/${id}`);
  return data;
}

export async function createSubmission(payload) {
  // payload: { assignmentId, userId, fileUrl, grade? }
  const { data } = await http.post("/Submissions", payload);
  return data;
}

export async function updateSubmission(id, payload) {
  await http.put(`/Submissions/${id}`, payload);
}

export async function deleteSubmission(id) {
  await http.delete(`/Submissions/${id}`);
}