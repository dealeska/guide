import React, { Component } from 'react';
import { Link } from 'react-router-dom'

export class FetchData extends Component {
  static displayName = FetchData.name;

  constructor(props) {
    super(props);
      this.state = { created: [], subscribed: [], courses: [], loading: true };
      this.renderSubsData = this.renderSubsData.bind(this);
      this.renderCreateData = this.renderCreateData.bind(this);
  }

    async componentDidMount() {
        await this.populateCreateCourses();
        await this.populateSubscribeCourses();
        this.setState({ courses: this.state.subscribed })
        console.log(this.state.courses)
        this.setState({ loading: false })
  }

  static renderForecastsTable(courses) {
    return (
        <div className="filter_wrapper">
            <div className="row">
                {courses.map(course =>
                    <div className="col-sm-4">
                        <div className="card bg-light mb-3" style={{ "maxWidth": "18rem", "minHeight": "250px", "maxHeight": "250px" }}>
                            <div className="card-header">{course.subject} <span style={{ "color": "grey", "fontSize": "12px", "opacity": "0.7" }}>{course.subjectArea}</span></div>
                            <div className="card-body">
                                <h5 className="card-title"><Link style={{ "color": "#B2EBF2" }} to={`/course/${course.id}`}>{course.name}</Link></h5>
                                <p className="card-text">{course.description}</p>
                            </div>
                        </div>
                    </div>
                )}
            </div>
        </div>
    );
    }

    renderCreateData() {
        this.setState({ courses: this.state.created })
    }

    renderSubsData() {
        this.setState({ courses: this.state.subscribed })
    }

  render() {
    let contents = this.state.loading
      ? <p><em>Loading...</em></p>
      : FetchData.renderForecastsTable(this.state.courses);

      return (
          <div >
              <br />
              <br />
              <br />
              <h1 style={{ "padding": "0 245px" }} id="tabelLabel" >My courses</h1>
              <p style={{ "padding": "0 245px" }}>This page contains created and subscribed courses</p>
              <nav style={{ "padding": "0 245px" }} className="nav">
                  <Link className="nav-link active" style={{ "color": "aqua"}} onClick={ this.renderSubsData }>Subscriptions</Link>
                  <Link className="nav-link" style={{ "color": "aqua" }} onClick={ this.renderCreateData }>Created</Link>
              </nav>
        {contents}
      </div>
    );
  }

  async populateCreateCourses() {
      const response = await fetch('courses/createdCourses', {
          method: 'GET',
          headers: {
              "Authorization": "Bearer " + window.sessionStorage.getItem('token')
          }
      });
      if (response.status != 200) {
          if (response.status == 401) {
              alert("You need authorized!")
          } else {
              const data = await response.json();
              alert(data.message)
          }
      } else {
          const data = await response.json();
          this.setState({ created: data });
      }
  }

    async populateSubscribeCourses() {
        const response = await fetch('courses/subscribedCourses', {
            method: 'GET',
            headers: {
                "Authorization": "Bearer " + window.sessionStorage.getItem('token')
            }
        });
        if (response.status != 200) {
            if (response.status == 401) {
                alert("You need authorized!")
            } else {
                const data = await response.json();
                alert(data.message)
            }
        } else {
            const data = await response.json();
            this.setState({ subscribed: data });
        }
    }
}
