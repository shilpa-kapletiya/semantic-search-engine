import requests
import pytest
import pandas as pd
import numpy as np
import scipy.stats
import json

from stopwatch import Stopwatch

#############################################################################################################
# urls
#############################################################################################################
baseUrl = "http://127.0.0.1:4321/"

searchUrl = baseUrl + "search"
indexUrl = baseUrl + "index"
indexSizeUrl = baseUrl + "indexsize"
#############################################################################################################

#############################################################################################################
# comment functions
#############################################################################################################
def get_search_results(query_text, limit = 20, expectedStatusCode = 200):
     response = requests.get(searchUrl + '?query_text=' + query_text + '&limit=' + str(limit))
     assert response.status_code == expectedStatusCode
     return response.json()

def get_index_size(expectedStatusCode = 200):
     response = requests.get(indexSizeUrl)
     assert response.status_code == expectedStatusCode
     return response.json()

def index_recipes(data, expectedStatusCode = 201, expectedErrorMessage = ""):
     response = requests.post(indexUrl, json=data)
     assert response.status_code == expectedStatusCode
     if expectedStatusCode != 201:
          assert response.json()['message'] == expectedErrorMessage
#############################################################################################################
# test search
#############################################################################################################

def test_search_limit():
    
     query= 'chickpea'

     results = get_search_results(query, 1)
     df = pd.DataFrame(results)
     assert len(df) == 1 

     results = get_search_results(query, 10)
     df = pd.DataFrame(results)
     assert len(df) == 10

     results = get_search_results(query, 50)
     df = pd.DataFrame(results)
     assert len(df) == 50

     results = get_search_results(query, 200)
     df = pd.DataFrame(results)
     assert len(df) == 200

def test_query_text_case_insensitive():
    
     queries = ['chickpea', 'Chickpea', 'ChickPea']
     first_query_actual_ids = []

     index = 0
     for query in queries:

          # fetch top 100 results as we want to match ids with expectd ids to determine the expected ranks
          results = get_search_results(query, 20)
          
          df = pd.DataFrame(results)

          if index == 0:
               first_query_actual_ids = df['id'].values.tolist()
          else:
               actual_ids = df['id'].values.tolist()

               assert first_query_actual_ids == actual_ids

          index += 1

def test_search_accuracy_with_pearsons_correlation_on_results():

     # take the following queries 
     queries = ['chickpea', 
                'paneer',
                'chicken burger',
                'thai green curry',
                'vegetable curry',
                'chilli con carne',
                'vegan curry and rice',
                'green presto pasta and salad',
                'creamy spinach rice with cheese',
                'mango flavour rice pudding with mixed nuts',
                'Thai chicken dish',
                'masala fried rice',
                'vegetarian pie or vegan pie',
                'Moroccan cuisine',
                'one pot chicken dishes'
                ]

     # top 10
     set_expected_ids = [
          [23, 877, 835, 175, 753, 38, 749, 9, 864, 184,31,814,4,32,75],                # chickpea
          [865, 37, 94, 727, 167, 121, 176, 81, 174, 709, 882, 730, 269, 178,687],      # paneer
          [45, 685, 5, 661, 669, 19, 560, 659, 402, 59, 589, 8, 139, 297, 803],         # chicken burger
          [126, 723, 718, 727, 130, 728, 821, 81, 265, 804, 877, 900, 683, 279, 840],   # thai green curry
          [900, 81, 813, 265, 861, 658, 176, 882, 877, 804, 269, 832, 855, 305, 23],    # vegetable curry
          [101, 103, 107, 102, 708, 106, 92,100, 110, 108, 111, 104, 112, 120, 871],    # chilli con carne
          [795, 23, 81, 284, 861, 877, 181, 176, 832, 882, 900, 658, 829, 808, 819],    # vegan curry and rice
          [621, 16, 50,  577, 585, 596, 84, 169, 589, 275, 592, 275, 580, 14,631],      # green presto pasta and salad
          [26, 801, 892, 401, 204, 894, 887, 168, 592, 843, 31, 364, 808, 610, 535],    # creamy spinach rice with cheese      
          [414, 445 ,466, 440, 443, 442, 233, 189, 817, 248, 440, 498, 475, 251, 418],  # mango flavour rice pudding with mixed nuts
          [683, 279, 130, 307, 655, 127, 657, 29, 126, 657, 689, 661, 656, 705, 690],   # Thai chicken dish                                                                   #Thai chicken dish  
          [538, 307, 178, 819, 80, 178, 176, 552, 127, 658, 547, 270, 168, 551, 535],   # masala fried rice  
          [797, 811, 793, 716, 863, 399, 517, 796, 841, 798, 399, 870, 608, 794, 796],  # vegetarian pie or vegan pie
          [676, 839, 704, 95, 184, 750, 97, 62, 746, 347, 336, 135, 344, 87, 335],      # Moroccan cuisine
          [174,667, 663, 294, 695, 682, 162, 700, 665, 666, 97, 57, 83, 680, 661]       # one pot chicken dishes
          ] 
     
     set_expected_ranks = []
     set_actual_ranks = []

     index = 0
     for query in queries:

          # fetch top 100 results as we want to match ids with expectd ids to determine the expected ranks
          results = get_search_results(query, 100)
          
          df = pd.DataFrame(results)
          actual_ids = df['id'].values.tolist()

          rank = 1
          a_ranks = []
          for actual_id in actual_ids[:15]:
              a_ranks.append(rank)
              rank += 1

          set_actual_ranks.insert(index, a_ranks)   

          # find expeced rank for this query results by matching the ids
          expeced_result_ranks = []
          for expected_id in set_expected_ids[index]:
               rank = actual_ids.index(expected_id) + 1
               expeced_result_ranks.append(rank)

          set_expected_ranks.insert(index, expeced_result_ranks)

          index += 1

     index = 0
     total_pearsons_r = 0

     for expected_ranks in set_expected_ranks:
          actual_ranks = set_actual_ranks[index]
          pearsons_correlation = scipy.stats.pearsonr(expected_ranks, actual_ranks)

          print('\n#' + str(index + 1) + ' Query: "' + str(queries[index]) + '" Pearson Correlation: ' + str(pearsons_correlation.statistic))
          
          total_pearsons_r += pearsons_correlation.statistic
          index += 1
     
     average_pearsons_r = total_pearsons_r / len(set_actual_ranks)

     print("\nAverage pearsons coefficient: " + str(average_pearsons_r))    
     assert average_pearsons_r >= 0.75 

def test_query_words_return_same_results_regardles_of_word_order():
    
     thai_green_curry_ids = []

     queries = ['thai green curry', 'green curry thai', 'curry thai green', 'thai curry green', 'green thai curry', 'curry green thai']
     
     expected_ranks = [1, 2, 3, 4, 5, 6, 7, 8, 9, 10]
     set_actual_ranks = []

     index = 0

     for query in queries:

          # fetch top 100 results as we want to match ids with expectd ids to determine the expected ranks
          results = get_search_results(query, 200)
          
          df = pd.DataFrame(results)
          actual_ids = df['id'].values.tolist()

          if index == 0:
               thai_green_curry_ids = actual_ids
          else:
               # find expeced rank for this query results by matching the ids
               result_ranks = []
               for actual_id in actual_ids[:10]:
                    rank = thai_green_curry_ids.index(actual_id) + 1
                    result_ranks.append(rank)

               set_actual_ranks.insert(index, result_ranks)

          index += 1

     index = 0
     total_pearsons_r = 0

     for actual_ranks in set_actual_ranks:
          pearsons_correlation = scipy.stats.pearsonr(expected_ranks, actual_ranks)

          print('\n#' + str(index + 1) + ' Query: "' + str(queries[index]) + '" Pearson Correlation: ' + str(pearsons_correlation.statistic))
          
          total_pearsons_r += pearsons_correlation.statistic
          index += 1
     
     average_pearsons_r = total_pearsons_r / len(set_actual_ranks)

     print("\nAverage pearsons coefficient: " + str(average_pearsons_r))    
     assert average_pearsons_r >= 0.9  # ass

def test_query_words_with_negative_meaning():
     
     # take the following queries 
     queries = [
          'pasta bake no tuna',                            # 1
          'pasta bake without tuna',                       # 2
          'pasta bake except tuna',                        # 3
          'pasta bake exclude tuna',                       # 4
          'pasta bake excluding tuna',                     # 5
          'pasta bake omit tuna',                          # 6
          'pasta bake omitting tuna',                      # 7
          'pasta bake not tuna',                           # 8
          'pasta bake not including tuna',                 # 9
          'pasta bake not including ham, tomato and tuna', # 10
          'pasta bake not including ham, tomato or tuna'   # 11
          ]

     exclusion_filters = [
          ['tuna'],                       # 1
          ['tuna'],                       # 2
          ['tuna'],                       # 3
          ['tuna'],                       # 4
          ['tuna'],                       # 5
          ['tuna'],                       # 6
          ['tuna'],                       # 7
          ['tuna'],                       # 8
          ['tuna'],                       # 9
          ['ham', 'tomato', 'tuna'],      # 10
          ['ham', 'tomato', 'tuna']       # 11
     ]
     # top 10
     set_expected_ids = [
          [644, 158, 600, 612, 598, 892, 150, 144, 614, 86],    # 1
          [644, 158, 600, 612, 598, 892, 150, 144, 614, 86],    # 2
          [644, 158, 600, 612, 598, 892, 150, 144, 614, 86],    # 3
          [644, 158, 600, 612, 598, 892, 150, 144, 614, 86],    # 4
          [644, 158, 600, 612, 598, 892, 150, 144, 614, 86],    # 5
          [644, 158, 600, 612, 598, 892, 150, 144, 614, 86],    # 6
          [644, 158, 600, 612, 598, 892, 150, 144, 614, 86],    # 7
          [644, 158, 600, 612, 598, 892, 150, 144, 614, 86],    # 8
          [644, 158, 600, 612, 598, 892, 150, 144, 614, 86],    # 9     
          [600, 892, 86, 28, 887, 642, 142, 88, 843, 610],      # 10     
          [600, 892, 86, 28, 887, 642, 142, 88, 843, 610]       # 11                         
          ] 
     
     set_expected_ranks = []
     set_actual_ranks = []

     index = 0
     for query in queries:

          # fetch top 100 results as we want to match ids with expectd ids to determine the expected ranks
          results = get_search_results(query, 100)
          
          # check for results containing any of the exclusion filters
          assert any(i in json.dumps(results) for i in exclusion_filters[index]) == False

          df = pd.DataFrame(results)
          actual_ids = df['id'].values.tolist()

          rank = 1
          a_ranks = []
          for actual_id in actual_ids[:10]:
              a_ranks.append(rank)
              rank += 1

          set_actual_ranks.insert(index, a_ranks)   

          # find expeced rank for this query results by matching the ids
          expeced_result_ranks = []
          for expected_id in set_expected_ids[index]:
               rank = actual_ids.index(expected_id) + 1
               expeced_result_ranks.append(rank)

          set_expected_ranks.insert(index, expeced_result_ranks)

          index += 1

     index = 0
     total_pearsons_r = 0

     for expected_ranks in set_expected_ranks:
          actual_ranks = set_actual_ranks[index]
          pearsons_correlation = scipy.stats.pearsonr(expected_ranks, actual_ranks)

          print('\n#' + str(index + 1) + ' Query: "' + str(queries[index]) + '" Pearson Correlation: ' + str(pearsons_correlation.statistic))
          
          total_pearsons_r += pearsons_correlation.statistic
          index += 1
     
     average_pearsons_r = total_pearsons_r / len(set_actual_ranks)

     print("\nAverage pearsons coefficient: " + str(average_pearsons_r))    
     assert average_pearsons_r >= 0.75  # assume min of 0.75


#############################################################################################################
# test indexing
#############################################################################################################

def test_index_with_limit():

     data = { 'limit': '10', 'index_all': 'False' }
     index_recipes(data)

     index_size = get_index_size()
     assert index_size == 10

def test_index_without_limit():

     data = { 'limit': '10', 'index_all': 'True' }
     index_recipes(data)

     index_size = get_index_size()
     assert index_size == 911

def test_search_timings():

     # take the following queries 
     queries = ['chickpea', 
                'paneer',
                'chicken burger',
                'thai green curry',
                'vegetable curry',
                'chilli con carne',
                'vegan curry and rice',
                'green presto pasta and salad',
                'creamy spinach rice with cheese',
                'mango flavour rice pudding with mixed nuts',
                'Thai chicken dish',
                'masala fried rice',
                'vegetarian pie or vegan pie',
                'Moroccan cuisine',
                'one pot chicken dishes',
                'pasta bake without tuna',                                  
                'pasta bake without ham, tomato',
                'pasta bake without ham or tomato',
                'pasta bake without ham, tomato or tuna' 
                ]
     
     total_timings = 0

     stopwatch = Stopwatch(3)

     index = 0
     for query in queries:

          stopwatch.start()

          get_search_results(query, 20)
          
          stopwatch.stop()

          print('\n#' + str(index + 1) + ' Query: "' + str(queries[index]) + '" Timing: ' + str(round(stopwatch.duration * 1000, 2)) + ' ms' ) 
          
          total_timings += round(stopwatch.duration * 1000, 2)

          stopwatch.reset()

          index += 1
     
     average_timings = total_timings / len(queries)

     print("\nAverage timing:", round(average_timings, 3), 'ms') 
     assert average_timings <= 500       

def test_query_words_with_negative_meaning_and_plural_exclusion_words():
     
     # take the following queries 
     queries = [
          'oat bar without peanuts',
          'pasta bake not including carrots',
          'soup no tomatoes',
          'soup no potatoes',
          'pie no cherries',
          'salad without radishes',
          'cake no strawberries',
          'jam no raspberries',
          'jam no blueberries'
          ]

     exclusion_words = [
          ['peanuts', 'peanut'], 
          ['carrots', 'carrot'],
          ['tomatoes', 'tomato'],
          ['potatoes', 'potato'],
          ['cherries', 'cherry'],
          ['radishes', 'radish'],
          ['strawberries', 'strawberry'],
          ['raspberries', 'raspberry'],
          ['blueberries', 'blueberry']
     ]

     index = 0
     for query in queries:

          # fetch top 200 results to check plural & singluar exclusion words are not included in any documents
          results = get_search_results(query, 200)

          assert any(i in json.dumps(results) for i in exclusion_words[index]) == False
     
          index += 1
