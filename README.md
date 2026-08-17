# Semantic Search Engine

This project demonstrates the use of AI and NLP techniques with a semantic search engine. Topic of food recipes is the data source. Project contains a search engine, REST API and web based UI. The project aims at creating a semantic search function to give end users results based on the meaning of the query text. The search also includes the ability to understand simple negative meanings like "pasta bake without tuna", "chicken curry no butter" and "brownies not including peanuts"

## Setup

### Search Engine

- pip install jupyterlab
- pip install notebook
- pip install numpy
- pip install pandas
- pip install matplotlib
- pip install torch
- pip install transformers
- pip install datasets

### REST API

- pip install Flas
- pip install Flask-Cors
- pip install -U flask-openapi3

### Database

- pip install "pymongo[srv]"

### Web UI

Install npm (node package manager)

- npm install -g npm

Used the following command to create a vanilla web appliction

- npx create-next-app@latest recipes-search-ui

To install the UI dependencies defined in package.json run the following

- npm start

### Testing

- pip install pytest

## Configuration

In **src/recipes-search** the configuration file **food_recipes_api_config.json** contains an entry for the database key. The placeholder value needs to be replaced with a valid mongodb connection string.

## Run

To start the jupyter notebook **semantic-search-and-rest-api.ipynb**, go to **src/recipes-search** then run the command

REST API is configured to use port 4321, with local development url: http://127.0.0.1:4321

- jupyter notebook

Need to run the whole notebook and the REST API section last as this is a long running process - will block other parts of the notebook. This is only for development mode not for production environment which will need a web server i.e. nginx setup.

To run the UI, go to **src/recipes-search-ui**, run the following command to start development web server then go to http://localhost:3000

- npm run dev

## Project Structure

1. The **poc** (proof of concept) folder contains initial investigations in semantic search in both python and C# (using ML.NET[1]). This was to trial different models, techniques and decide on the most promising one based on accuracy of results.

2. The **src** folder contains two parts
   - **recipes-search**: python related code in jupyter to perform indexing, semantic search functionality. Search uses sentence transformer[2,3] and pytorch[4] with pre-trained large language model: **multi-qa-mpnet-base-cos-v1**[5]. The jupiter notebook **semantic-search-and-rest-api.ipynb** also contains a Search REST API to expose searching and indexing. The Flask[6] library is used to create the REST API. We use OpenAPI[7] based documentation on the API which is available on http://127.0.0.1:4321/openapi when runnnig the api. The search API documents the available endpoints
     - http://127.0.0.1:4321/openapi/index for indexing
     - http://127.0.0.1:4321/openapi/search for searching
     - http://127.0.0.1:4321/openapi/indexsize to return number of recipes in corpus

   - **recipes-search-ui**: a simple web application to perfrom search using the REST API. Written using the React[8,9] framework.

3. The **tests** folder contains integration tests, written in python. These tests invoke the Search REST API to verify search engine's processes including indexing and searching.

## **_References_**

[1] Ankit Asthana, Introducing ML.NET: Cross-platform, Proven and Open Source Machine Learning Framework [Online], blogs.msdn.microsoft.com, https://dotnet.microsoft.com/en-us/apps/machinelearning-ai/ml-dotnet (accessed 25 September 2024).

[2] Ashish Vaswani, Et el., <em>Attention is All you Need</em>, Advances in Neural Information Processing Systems, 30. Curran Associates, Inc, 2017.

[3] Reimers, Nils and Gurevych, Iryna, <em>Sentence-BERT: Sentence Embeddings using Siamese BERT-Networks</em>, Association for Computational Linguistics, Nov 2019.

[4] Adam Paszke, Et al, PyTorch Github [Online], https://github.com/pytorch/pytorch (accessed 26 September 2024).

[5] Hugging Face, Sentence Transformer Model [Online], https://huggingface.co/sentence-transformers/multi-qa-mpnet-base-cos-v1 (accesses 27 September 2024).

[6] Armin Ronacher, Flask GitHub [Online], https://github.com/pallets/flask (accesses 27 September 2024).

[7] The OpenAPI Initiative [Online], https://learn.openapis.org/ (accesses 27 September 2024).

[8] Jordan Walke Et al, JS Apps at Facebook, YouTube [Online], https://www.youtube.com/watch?v=GW0rj4sNH2w 22 Oct 2018 (accesses 27 September 2024).

[9] Meta, React [Online], https://react.dev/ (accesses 27 September 2024).
