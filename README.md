# 👋 Hi, I'm Sai Shishir Koppula

**ML & Backend Engineer · MS Computer Science @ UNT (May 2026)**
🌐 https://shishirkoppula.vercel.app

---

Most new grads talk about building things. I ship them, then keep them running.

I build ML and backend systems in Python — RAG, NLP, and the APIs that serve them. My favorite kind of work is the unglamorous part: the bug you only catch because you were actually measuring.

**Case in point — DocPilot:** I built an eval harness to score answer quality against a curated Q/A set. That harness is how I caught a silent embedding-model deprecation from a stack trace, swapped the config, and re-indexed the whole corpus to bring retrieval back. Most people never find that bug because they never built the thing that surfaces it.

I work with LLM APIs, RAG, and agentic workflows because that's where the hard problems are right now — not because it's trendy.

---

## 🛠️ Stack I ship with

**ML / Data** · Python · scikit-learn · NLP (TF-IDF, Word2Vec, GloVe) · RAG · LangChain · ChromaDB · embeddings · pandas
**Backend & APIs** · FastAPI · Node.js · Express.js · REST APIs · Celery · Redis
**Databases** · PostgreSQL · MySQL · MongoDB
**Cloud & DevOps** · AWS (S3, Lambda, SQS, DynamoDB, EKS) · Docker · CI/CD · Git
**Testing** · pytest · JUnit · Jest

---

## 🚀 What I've built

| Project | What it does | Stack |
|---------|--------------|-------|
| 🤖 **[DocPilot](https://github.com/shishirreddyyk/docpilot)** | RAG document assistant with semantic search + a Q/A API. Eval harness caught a silent embedding-model deprecation and I fixed retrieval end to end. | Python, LangChain, ChromaDB, FastAPI |
| 🔌 **[MCP DocPilot Server](https://github.com/shishirreddyyk/mcp-docpilot-server)** | MCP server exposing DocPilot retrieval over stdio + streamable-HTTP, swappable embedding backend. | FastMCP, ChromaDB, Python |
| 🩺 **[clinical-genai-service](https://github.com/shishirreddyyk/clinical-genai-service)** | GenAI service over the Anthropic API, backed by a JUnit test suite. | Java 17, Spring Boot, Anthropic API |
| ☁️ **[CloudStream](https://github.com/shishirreddyyk/cloudstream)** | Event-driven serverless pipeline fanning records through AWS. | S3, Lambda, SQS, DynamoDB |
| 👁️ **[YOLO Detect API](https://github.com/shishirreddyyk/yolo-detect-api)** | Object-detection inference behind a FastAPI endpoint. | FastAPI, YOLOv8, Python |

Also: as a full-stack intern at TeckTown I cut redundant API calls ~40% with request batching and caching, brought down PostgreSQL query latency with index tuning, and shipped a React/TypeScript component library the team reused across features.

---

## 🏅 Certifications

Anthropic Academy — AI Fluency: Framework & Foundations · Anthropic Academy — Claude 101 · Salesforce Certified Platform Developer · Data Science with Python (Bootcamp)

---

## 💬 Let's connect

[LinkedIn](https://linkedin.com/in/shishirreddyy) · SaiShishirKoppula@my.unt.edu

*Based in Texas · Open to ML Engineer, Backend & ML-adjacent SWE roles. If you're building something hard and need someone who actually ships, let's talk.*
