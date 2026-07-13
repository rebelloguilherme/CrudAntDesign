import axios from "axios";

const axiosClient = axios.create({
  baseURL: "http://localhost:5180/api",
});

export default axiosClient;
