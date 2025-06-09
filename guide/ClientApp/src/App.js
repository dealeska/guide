import React, { Component } from 'react';
import { Route, Switch } from 'react-router-dom';
import { Layout } from './components/Layout';
import { Home } from './components/Home';
import { FetchData } from './components/FetchData';
import { Creator } from './components/Creator';
import { Course } from './components/Course'
import { Step } from './components/Step'

import './custom.css'
import './components/ColorsSheet.css'

export default class App extends Component {
  static displayName = App.name;

  render () {
    return (
      <Layout>
        <Route exact path='/' component={Home} />
        <Switch>
          <Route path='/counter/:id' component={Creator} />
          <Route path='/create' component={Creator} />
        </Switch>
        <Route path='/mycourses' component={FetchData} />
        <Switch>
          <Route path='/course/:id/step/:id' component={Step} />
          <Route path='/course/:id' component={Course} />
        </Switch>
      </Layout>
    );
  }
}
