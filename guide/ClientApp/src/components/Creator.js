import React, { Component } from 'react';
import { Adder } from './Adder'

export class Creator extends Component {
  static displayName = Creator.name;

  constructor(props) {
    super(props);
      this.state = {
              name: '',
              subject: '',
              subjectArea: '',
          description: '',
          steps: []
      };
      this.creatorCourse = this.creatorCourse.bind(this);
      this.handleChange = this.handleChange.bind(this)
      this.populateStepData = this.populateStepData.bind(this)
    }

    componentDidMount() {
        this.state.loading = true
        console.log(this.state.loading)
        console.log(this.props.location.courseId)
        if (this.props.location.courseId) {
           this.populateStepData()
        }
    }

    async populateStepData() {
        const response = await fetch(`courses/${this.props.location.courseId}`,
            {
                method: 'GET',
                headers: {
                    "Authorization": "Bearer " + window.sessionStorage.getItem('token')
                }
            });
        const data = await response.json();
        console.log('data : ', data)
        this.setState({
            name: data.course.name,
            subject: data.course.subject,
            subjectArea: data.course.subjectArea,
            description: data.course.description,
            steps: data.course.steps
    });
    }

    handleChange(event) {
        this.setState({ [event.target.name]: event.target.value });
    }

    creatorCourse() {
        if (this.props.location.courseId) {
            this.edit();
        }
        else {
            this.addCourse()
        }
    }

    async edit() {
        const response = await fetch(`courses/${this.props.location.courseId}`, {
            method: 'POST',
            body: JSON.stringify(this.state),
            headers: {
                "Content-Type": "Application/json",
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
        }
        this.props.history.push(`/course/${this.props.location.courseId}`)
    }

    async addCourse() {
        const response = await fetch('courses', {
            method: 'PUT',
            body: JSON.stringify(this.state),
            headers: {
                "Content-Type": "Application/json",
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
            this.props.history.push(`/course/${data.id}`)
        }
    }

    render() {
        return (
            
            <div style={{ "padding": "0 245px" }}>
                <br />
                <br />
                <br />
                <h1>Creator</h1>

                <p>This is a creator for your course.</p>
                <p>Please fill all text inputs.</p>
                <p>It's help others to find your course :)</p>

                <div className="form-row">
                    <div className="form-group col-md-6">
                        <label for="inputName">Name</label>
                        <input type="text" name="name" maxlength="50" onChange={this.handleChange} className="form-control" aria-required="true" id="inputName" placeholder="course1" value={this.state.name} />
                    </div>
                    <div className="form-group col-md-6">
                        <label for="inputSubject">Subject</label>
                        <input type="text" name="subject" maxlength="50" onChange={this.handleChange} className="form-control" aria-required="true" id="inputSubject" placeholder="music" value={this.state.subject} />
                    </div>
                </div>
                <div className="form-group">
                    <label for="inputArea">SubjectArea</label>
                    <input type="text" name="subjectArea" maxlength="50" onChange={this.handleChange} className="form-control" id="inputArea" placeholder="guitar" value={this.state.subjectArea} />
                </div>
                <div className="form-group">
                    <label for="inputDescription">Description</label>
                    <input type="text" name="description" maxlength="200" onChange={this.handleChange} className="form-control" id="inputDescription" placeholder="I teach you playing a guitar!" value={this.state.description} />
                </div>

                <button className="btn btn-primary" onClick={this.creatorCourse}>Apply</button>
                {(window.sessionStorage.getItem('token') && this.props.location.courseId) ?
                    <div>
                            <div className="card" style={{ "width": "100%" }}>
                                <div className="card-body">
                                    {this.state.steps.map(step =>
                                        <div>
                                            <h5 className="card-title">
                                                {step.numberOfSteps}. {step.header}
                                            </h5>
                                            <Adder id={this.props.location.courseId} history={this.props.history} step={step} />
                                        </div>
                                    )}
                                </div>
                            </div>
                        
                    </div>
                    : null}
            </div>
        );
    }
}
