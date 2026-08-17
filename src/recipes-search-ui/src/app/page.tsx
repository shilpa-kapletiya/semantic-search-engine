'use client'

import styles from "./search.module.css";

import React, { useState } from 'react';
import axios from 'axios';

export default function Home() {

  const [recipes, setRecipes] = useState(null);
  const [queryText, setQueryText] = useState(null);
  const [error, setError] = useState(false);

  async function searchRecipes(queryText) {
  
    if (!queryText){
      setRecipes([])
      setError(false)
      setQueryText(null)
      return;
    }

    try {
      setQueryText(queryText)

      const { data } = await axios.get(`http://127.0.0.1:4321/search?query_text=${queryText}&limit=30`);
      
      setRecipes(data)
      setError(false)

    } catch(ex) {
      console.log(ex);
      setError(true);
    }
  }

  return (
    <main className={styles.main}>
      <div className={styles.title}>
        <h1>Search for Recipes</h1>
      </div>
      
      <div className={styles.search}>
           <input 
           type="text" 
           id="search" 
           placeholder="Enter text to find recipes" 
           className={styles.inputsearch} 
           onKeyDown={(e) => { 
                        if (e.key === "Enter") { 
                          searchRecipes(e.target.value); 
                        } 
                    }} >

           </input>
      </div>

      <div>
        <h3>
          <p className={styles.errorlabel}>{error === true ? 'Sorry, an error has occured, try again later' : ''}</p>
          <p className={styles.resultslabel}>{queryText ? '' : 'Please enter words or phase to search for recipes'}</p>
        </h3>
      </div>

     { 
     <div>
        <div className={styles.results}>

          <table className={styles.tbl}>
              <thead className={styles.tblheader}>
                  <tr>
                      <th>Name</th>
                      <th>Description</th>
                      <th>Author</th>
                      <th>Rating</th>
                      <th>Type</th>
                      <th>Level</th>
                      <th>Time Prep/Cooking</th>
                      <th></th>
                  </tr>
              </thead>
              <tbody>
                  {recipes && recipes.map(recipe =>
                    <tr key={recipe.id} className={styles.tbltr}>
                      <td className={styles.tbltd}>{recipe.name}</td>
                      <td className={styles.tbltd}>{recipe.description}</td>
                      <td className={styles.tbltd}>{recipe.author}</td>
                      <td className={styles.tbltdc}>{recipe.rattings}</td>
                      <td className={styles.tbltdc}>{recipe.subcategory}</td>
                      <td className={styles.tbltdc}>{recipe.difficult}</td>
                      <td className={styles.tbltdc}>{recipe.times.Preparation} / {recipe.times.Cooking} </td>
                      <td className={styles.tbltdc}>
                        <a href={recipe.url} target="_blank">Link</a> 
                      </td>
                    </tr>
                  )}
              </tbody>
          </table>
        </div>
      </div>
      }
    </main>
  );
}
