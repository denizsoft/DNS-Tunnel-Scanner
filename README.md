# DNS Tunnel Scanner 🚀

![License](https://img.shields.io/badge/license-MIT-blue.svg) ![Platform](https://img.shields.io/badge/platform-Windows-lightgrey.svg) ![Language](https://img.shields.io/badge/language-C%23-green.svg)

A high-speed, multi-threaded DNS scanner developed in C# (Windows Forms). This tool is specifically designed to identify DNS servers that support recursion and allow **DNS Tunneling** traffic (tested with tools like **SlipStream**, **Iodine**, and **DNSTT**).

Unlike generic DNS scanners, this tool uses a **smart validation logic** (Random Subdomains) to bypass DNS caching and verify if the target server can truly communicate with your authoritative nameserver.

## ✨ Key Features

* **Smart Tunnel Detection:** Generates unique random subdomains (e.g., `x7a2b.s.yourdomain.com`) for every query to ensure the response is fresh and not cached.
* **Recursive Validation:** Specifically accepts `NXDOMAIN` (Non-Existent Domain) responses as "Success" if they originate from your authoritative server, confirming the tunnel path is open.
* **High Performance:** Built on .NET `Parallel.ForEach` to scan thousands of IPs concurrently without freezing the UI.
* **CIDR Support:** Automatically parses and expands CIDR ranges (e.g., `1.2.3.0/24`) into individual IPs.
* **Workflow Management:**
    * **Pause/Resume:** Stop the scan temporarily and resume later.
    * **Save Project:** Save the list of remaining (unscanned) IPs to a file to continue the scan another time.
    * **Random Sampling:** Option to scan a random subset (e.g., 2000 IPs) from large CIDR ranges to save time.
* **Real-time Analytics:** Color-coded buffered logging and a sortable data grid (sorted by response time/latency).

## 🛠️ How It Works

Standard DNS scanners often yield false positives by checking cached records. This tool works differently:

1.  It takes an IP from your list.
2.  It constructs a query for a **random subdomain** on your target domain (e.g., `[random_guid].s.yourdomain.com`).
3.  It analyzes the response:
    * ✅ **Success:** `NOERROR` (with IP) or `NXDOMAIN` (Tunnel is alive and reachable).
    * ❌ **Fail:** `REFUSED`, `SERVFAIL`, or `TIMEOUT`.

## 🚀 Getting Started

1.  **Prerequisites:** You need a domain pointed to your DNS Tunnel Server (e.g., SlipStream server).
2.  **Input:** Load a `.txt` or `.cidrs` file containing IP addresses or CIDR ranges.
3.  **Configuration:**
    * **Domain:** Enter your tunnel domain (e.g., `s.example.com`).
    * **Timeout:** Set the timeout in milliseconds (default: 1000ms).
    * **Concurrency:** Set the number of threads (e.g., 120).
4.  **Scan:** Click **Start Scan**.
5.  **Export:** Save the "Green" (working) IPs to a text file sorted by speed.

## ⚠️ Disclaimer

This tool is intended for network research and security testing purposes only. Please use responsibly and ensure you have authorization to scan the target networks.

## 📜 License

This project is licensed under the MIT License.
