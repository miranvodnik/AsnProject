//
//	This file was generated with ANGLR compiler
//
using System;
using System.Runtime.Serialization;
using System.Collections.Generic;

using Anglr.Parser.Core;
using Anglr.Parser.SyntaxTree;
using Anglr.Parser.Walker;
namespace Csharp.Parser
{
	//
	// class associated with syntax rule type-parameter-constraints
	//

	[DataContract]
	public class	type_parameter_constraints : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule type-parameter-constraints
		public enum production_kind : ushort	// enumerated production(s) of syntax rule type-parameter-constraints
		{
			g_type_parameter_constraints_1 = 1,	// primary-constraint

			g_type_parameter_constraints_2 = 2,	// secondary-constraints

			g_type_parameter_constraints_3 = 3,	// constructor-constraint

			g_type_parameter_constraints_4 = 4,	// primary-constraint ',' secondary-constraints

			g_type_parameter_constraints_5 = 5,	// primary-constraint ',' constructor-constraint

			g_type_parameter_constraints_6 = 6,	// secondary-constraints ',' constructor-constraint

			g_type_parameter_constraints_7 = 7,	// primary-constraint ',' secondary-constraints ',' constructor-constraint

		};
		#endregion
		#region production markers associated with the syntax rule type-parameter-constraints

		// markers associated with production: type-parameter-constraints -> primary-constraint

		public enum production_marker_1 : ushort
		{
			m_primary_constraint,
			final
		};

		// markers associated with production: type-parameter-constraints -> secondary-constraints

		public enum production_marker_2 : ushort
		{
			m_secondary_constraints,
			final
		};

		// markers associated with production: type-parameter-constraints -> constructor-constraint

		public enum production_marker_3 : ushort
		{
			m_constructor_constraint,
			final
		};

		// markers associated with production: type-parameter-constraints -> primary-constraint ',' secondary-constraints

		public enum production_marker_4 : ushort
		{
			m_primary_constraint,
			m_secondary_constraints,
			final
		};

		// markers associated with production: type-parameter-constraints -> primary-constraint ',' constructor-constraint

		public enum production_marker_5 : ushort
		{
			m_primary_constraint,
			m_constructor_constraint,
			final
		};

		// markers associated with production: type-parameter-constraints -> secondary-constraints ',' constructor-constraint

		public enum production_marker_6 : ushort
		{
			m_secondary_constraints,
			m_constructor_constraint,
			final
		};

		// markers associated with production: type-parameter-constraints -> primary-constraint ',' secondary-constraints ',' constructor-constraint

		public enum production_marker_7 : ushort
		{
			m_primary_constraint,
			m_secondary_constraints,
			m_constructor_constraint,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule type-parameter-constraints

		// Constructor declaration(s) associated with production(s) of syntax rule type-parameter-constraints

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints -> primary-constraint

		//

		public type_parameter_constraints (primary_constraint p_primary_constraint) : base ((uint) ProductionID._type_parameter_constraints_ID, (uint) production_kind.g_type_parameter_constraints_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_primary_constraint = p_primary_constraint;
		}

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints -> secondary-constraints

		//

		public type_parameter_constraints (secondary_constraints p_secondary_constraints) : base ((uint) ProductionID._type_parameter_constraints_ID, (uint) production_kind.g_type_parameter_constraints_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_secondary_constraints = p_secondary_constraints;
		}

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints -> constructor-constraint

		//

		public type_parameter_constraints (constructor_constraint p_constructor_constraint) : base ((uint) ProductionID._type_parameter_constraints_ID, (uint) production_kind.g_type_parameter_constraints_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_constructor_constraint = p_constructor_constraint;
		}

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints -> primary-constraint ',' secondary-constraints

		//

		public type_parameter_constraints (primary_constraint p_primary_constraint, SyntaxTreeToken p_token, secondary_constraints p_secondary_constraints) : base ((uint) ProductionID._type_parameter_constraints_ID, (uint) production_kind.g_type_parameter_constraints_4)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_primary_constraint = p_primary_constraint;
			children[1] = m_comma = p_token;
			children[2] = m_secondary_constraints = p_secondary_constraints;
		}

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints -> primary-constraint ',' constructor-constraint

		//

		public type_parameter_constraints (primary_constraint p_primary_constraint, SyntaxTreeToken p_token, constructor_constraint p_constructor_constraint) : base ((uint) ProductionID._type_parameter_constraints_ID, (uint) production_kind.g_type_parameter_constraints_5)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_primary_constraint = p_primary_constraint;
			children[1] = m_comma = p_token;
			children[2] = m_constructor_constraint = p_constructor_constraint;
		}

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints -> secondary-constraints ',' constructor-constraint

		//

		public type_parameter_constraints (secondary_constraints p_secondary_constraints, SyntaxTreeToken p_token, constructor_constraint p_constructor_constraint) : base ((uint) ProductionID._type_parameter_constraints_ID, (uint) production_kind.g_type_parameter_constraints_6)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_secondary_constraints = p_secondary_constraints;
			children[1] = m_comma = p_token;
			children[2] = m_constructor_constraint = p_constructor_constraint;
		}

		//
		// Constructor associated with the following production(s)
		// type-parameter-constraints -> primary-constraint ',' secondary-constraints ',' constructor-constraint

		//

		public type_parameter_constraints (primary_constraint p_primary_constraint, SyntaxTreeToken p_token, secondary_constraints p_secondary_constraints, SyntaxTreeToken p_token_1, constructor_constraint p_constructor_constraint) : base ((uint) ProductionID._type_parameter_constraints_ID, (uint) production_kind.g_type_parameter_constraints_7)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_primary_constraint = p_primary_constraint;
			children[1] = m_comma = p_token;
			children[2] = m_secondary_constraints = p_secondary_constraints;
			children[3] = m_comma_1 = p_token_1;
			children[4] = m_constructor_constraint = p_constructor_constraint;
		}

		public type_parameter_constraints () { }

		// Copy constructor

		public type_parameter_constraints (type_parameter_constraints p_type_parameter_constraints) : base (p_type_parameter_constraints.id, p_type_parameter_constraints.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_type_parameter_constraints.appInfo;
			switch ((production_kind) p_type_parameter_constraints.kind)
			{
				case production_kind.g_type_parameter_constraints_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_primary_constraint = (p_type_parameter_constraints.m_primary_constraint != null) ? new primary_constraint (p_type_parameter_constraints.m_primary_constraint) : null) != null) m_primary_constraint.parent = this;
					break;
				case production_kind.g_type_parameter_constraints_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_secondary_constraints = (p_type_parameter_constraints.m_secondary_constraints != null) ? new secondary_constraints (p_type_parameter_constraints.m_secondary_constraints) : null) != null) m_secondary_constraints.parent = this;
					break;
				case production_kind.g_type_parameter_constraints_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_constructor_constraint = (p_type_parameter_constraints.m_constructor_constraint != null) ? new constructor_constraint (p_type_parameter_constraints.m_constructor_constraint) : null) != null) m_constructor_constraint.parent = this;
					break;
				case production_kind.g_type_parameter_constraints_4:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_primary_constraint = (p_type_parameter_constraints.m_primary_constraint != null) ? new primary_constraint (p_type_parameter_constraints.m_primary_constraint) : null) != null) m_primary_constraint.parent = this;
					if ((children [1] = m_comma = (p_type_parameter_constraints.m_comma != null) ? new SyntaxTreeToken (p_type_parameter_constraints.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_secondary_constraints = (p_type_parameter_constraints.m_secondary_constraints != null) ? new secondary_constraints (p_type_parameter_constraints.m_secondary_constraints) : null) != null) m_secondary_constraints.parent = this;
					break;
				case production_kind.g_type_parameter_constraints_5:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_primary_constraint = (p_type_parameter_constraints.m_primary_constraint != null) ? new primary_constraint (p_type_parameter_constraints.m_primary_constraint) : null) != null) m_primary_constraint.parent = this;
					if ((children [1] = m_comma = (p_type_parameter_constraints.m_comma != null) ? new SyntaxTreeToken (p_type_parameter_constraints.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_constructor_constraint = (p_type_parameter_constraints.m_constructor_constraint != null) ? new constructor_constraint (p_type_parameter_constraints.m_constructor_constraint) : null) != null) m_constructor_constraint.parent = this;
					break;
				case production_kind.g_type_parameter_constraints_6:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_secondary_constraints = (p_type_parameter_constraints.m_secondary_constraints != null) ? new secondary_constraints (p_type_parameter_constraints.m_secondary_constraints) : null) != null) m_secondary_constraints.parent = this;
					if ((children [1] = m_comma = (p_type_parameter_constraints.m_comma != null) ? new SyntaxTreeToken (p_type_parameter_constraints.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_constructor_constraint = (p_type_parameter_constraints.m_constructor_constraint != null) ? new constructor_constraint (p_type_parameter_constraints.m_constructor_constraint) : null) != null) m_constructor_constraint.parent = this;
					break;
				case production_kind.g_type_parameter_constraints_7:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_primary_constraint = (p_type_parameter_constraints.m_primary_constraint != null) ? new primary_constraint (p_type_parameter_constraints.m_primary_constraint) : null) != null) m_primary_constraint.parent = this;
					if ((children [1] = m_comma = (p_type_parameter_constraints.m_comma != null) ? new SyntaxTreeToken (p_type_parameter_constraints.m_comma) : null) != null) m_comma.parent = this;
					if ((children [2] = m_secondary_constraints = (p_type_parameter_constraints.m_secondary_constraints != null) ? new secondary_constraints (p_type_parameter_constraints.m_secondary_constraints) : null) != null) m_secondary_constraints.parent = this;
					if ((children [3] = m_comma_1 = (p_type_parameter_constraints.m_comma_1 != null) ? new SyntaxTreeToken (p_type_parameter_constraints.m_comma_1) : null) != null) m_comma_1.parent = this;
					if ((children [4] = m_constructor_constraint = (p_type_parameter_constraints.m_constructor_constraint != null) ? new constructor_constraint (p_type_parameter_constraints.m_constructor_constraint) : null) != null) m_constructor_constraint.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "type_parameter_constraints" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new type_parameter_constraints (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_primary_constraint?.Dispose ();
			m_secondary_constraints?.Dispose ();
			m_constructor_constraint?.Dispose ();
			m_comma?.Dispose ();
			m_comma_1?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule type-parameter-constraints

		// Content changing function(s) associated with production(s) of syntax rule type-parameter-constraints

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints -> primary-constraint

		//

		public void change(primary_constraint p_primary_constraint)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_primary_constraint = p_primary_constraint;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints -> secondary-constraints

		//

		public void change(secondary_constraints p_secondary_constraints)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_secondary_constraints = p_secondary_constraints;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints -> constructor-constraint

		//

		public void change(constructor_constraint p_constructor_constraint)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_constructor_constraint = p_constructor_constraint;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints -> primary-constraint ',' secondary-constraints

		//

		public void change(primary_constraint p_primary_constraint, SyntaxTreeToken p_token, secondary_constraints p_secondary_constraints)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_4;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_primary_constraint = p_primary_constraint;
			children [1] = m_comma = p_token;
			children [2] = m_secondary_constraints = p_secondary_constraints;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints -> primary-constraint ',' constructor-constraint

		//

		public void change(primary_constraint p_primary_constraint, SyntaxTreeToken p_token, constructor_constraint p_constructor_constraint)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_5;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_primary_constraint = p_primary_constraint;
			children [1] = m_comma = p_token;
			children [2] = m_constructor_constraint = p_constructor_constraint;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints -> secondary-constraints ',' constructor-constraint

		//

		public void change(secondary_constraints p_secondary_constraints, SyntaxTreeToken p_token, constructor_constraint p_constructor_constraint)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_6;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_secondary_constraints = p_secondary_constraints;
			children [1] = m_comma = p_token;
			children [2] = m_constructor_constraint = p_constructor_constraint;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// type-parameter-constraints -> primary-constraint ',' secondary-constraints ',' constructor-constraint

		//

		public void change(primary_constraint p_primary_constraint, SyntaxTreeToken p_token, secondary_constraints p_secondary_constraints, SyntaxTreeToken p_token_1, constructor_constraint p_constructor_constraint)
		{
			_init ();
			this.kind = (uint) production_kind.g_type_parameter_constraints_7;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_primary_constraint = p_primary_constraint;
			children [1] = m_comma = p_token;
			children [2] = m_secondary_constraints = p_secondary_constraints;
			children [3] = m_comma_1 = p_token_1;
			children [4] = m_constructor_constraint = p_constructor_constraint;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule type-parameter-constraints
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_primary_constraint != null) && m_primary_constraint.checkInclusion (element) ||
				(m_secondary_constraints != null) && m_secondary_constraints.checkInclusion (element) ||
				(m_constructor_constraint != null) && m_constructor_constraint.checkInclusion (element) ||
				(m_comma != null) && m_comma.checkInclusion (element) ||
				(m_comma_1 != null) && m_comma_1.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule type-parameter-constraints

		//
		// emit production tree node associated with any production of syntax rule type-parameter-constraints
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_type_parameter_constraints_1:
					// emit syntax tree node associated with production
					// type-parameter-constraints: primary-constraint

					s += m_primary_constraint.Emit (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_2:
					// emit syntax tree node associated with production
					// type-parameter-constraints: secondary-constraints

					s += m_secondary_constraints.Emit (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_3:
					// emit syntax tree node associated with production
					// type-parameter-constraints: constructor-constraint

					s += m_constructor_constraint.Emit (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_4:
					// emit syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' secondary-constraints

					s += m_primary_constraint.Emit (depth - 1);
					s += " ";
					s += m_comma.Emit (depth - 1);
					s += " ";
					s += m_secondary_constraints.Emit (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_5:
					// emit syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' constructor-constraint

					s += m_primary_constraint.Emit (depth - 1);
					s += " ";
					s += m_comma.Emit (depth - 1);
					s += " ";
					s += m_constructor_constraint.Emit (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_6:
					// emit syntax tree node associated with production
					// type-parameter-constraints: secondary-constraints ',' constructor-constraint

					s += m_secondary_constraints.Emit (depth - 1);
					s += " ";
					s += m_comma.Emit (depth - 1);
					s += " ";
					s += m_constructor_constraint.Emit (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_7:
					// emit syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' secondary-constraints ',' constructor-constraint

					s += m_primary_constraint.Emit (depth - 1);
					s += " ";
					s += m_comma.Emit (depth - 1);
					s += " ";
					s += m_secondary_constraints.Emit (depth - 1);
					s += " ";
					s += m_comma_1.Emit (depth - 1);
					s += " ";
					s += m_constructor_constraint.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule type-parameter-constraints
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "type_parameter_constraints (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_type_parameter_constraints_1:
					// emit syntax tree node associated with production
					// type-parameter-constraints: primary-constraint

					s += m_primary_constraint.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_2:
					// emit syntax tree node associated with production
					// type-parameter-constraints: secondary-constraints

					s += m_secondary_constraints.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_3:
					// emit syntax tree node associated with production
					// type-parameter-constraints: constructor-constraint

					s += m_constructor_constraint.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_4:
					// emit syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' secondary-constraints

					s += m_primary_constraint.EmitProductionTree (depth - 1);
					s += ' ';
					s += "comma";
					s += ' ';
					s += m_secondary_constraints.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_5:
					// emit syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' constructor-constraint

					s += m_primary_constraint.EmitProductionTree (depth - 1);
					s += ' ';
					s += "comma";
					s += ' ';
					s += m_constructor_constraint.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_6:
					// emit syntax tree node associated with production
					// type-parameter-constraints: secondary-constraints ',' constructor-constraint

					s += m_secondary_constraints.EmitProductionTree (depth - 1);
					s += ' ';
					s += "comma";
					s += ' ';
					s += m_constructor_constraint.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_type_parameter_constraints_7:
					// emit syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' secondary-constraints ',' constructor-constraint

					s += m_primary_constraint.EmitProductionTree (depth - 1);
					s += ' ';
					s += "comma";
					s += ' ';
					s += m_secondary_constraints.EmitProductionTree (depth - 1);
					s += ' ';
					s += "comma";
					s += ' ';
					s += m_constructor_constraint.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule type-parameter-constraints

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			type_parameter_constraints.production_kind kind = (type_parameter_constraints.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_1:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint

						m_primary_constraint.Visit (visitor, appData);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_2:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: secondary-constraints

						m_secondary_constraints.Visit (visitor, appData);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_3:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: constructor-constraint

						m_constructor_constraint.Visit (visitor, appData);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_4:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' secondary-constraints

						m_primary_constraint.Visit (visitor, appData);
						m_comma.Visit (visitor, appData);
						m_secondary_constraints.Visit (visitor, appData);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_5:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' constructor-constraint

						m_primary_constraint.Visit (visitor, appData);
						m_comma.Visit (visitor, appData);
						m_constructor_constraint.Visit (visitor, appData);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_6:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: secondary-constraints ',' constructor-constraint

						m_secondary_constraints.Visit (visitor, appData);
						m_comma.Visit (visitor, appData);
						m_constructor_constraint.Visit (visitor, appData);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_7:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' secondary-constraints ',' constructor-constraint

						m_primary_constraint.Visit (visitor, appData);
						m_comma.Visit (visitor, appData);
						m_secondary_constraints.Visit (visitor, appData);
						m_comma_1.Visit (visitor, appData);
						m_constructor_constraint.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_primary_constraint?.reparent (this);
			m_secondary_constraints?.reparent (this);
			m_constructor_constraint?.reparent (this);
			m_comma?.reparent (this);
			m_comma_1?.reparent (this);

		}

		//
		// initialize object associated with syntax rule type-parameter-constraints
		//

		public void _init ()
		{
			m_primary_constraint = null;
			m_secondary_constraints = null;
			m_constructor_constraint = null;
			m_comma = null;
			m_comma_1 = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule type-parameter-constraints

		// counter of all nodes associated with syntax rule type-parameter-constraints
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule type-parameter-constraints
		[DataMember (Name = "m_primary_constraint")] public primary_constraint m_primary_constraint { get; private set; }
		[DataMember (Name = "m_secondary_constraints")] public secondary_constraints m_secondary_constraints { get; private set; }
		[DataMember (Name = "m_constructor_constraint")] public constructor_constraint m_constructor_constraint { get; private set; }
		[DataMember (Name = "m_comma")] public SyntaxTreeToken m_comma { get; private set; }
		[DataMember (Name = "m_comma_1")] public SyntaxTreeToken m_comma_1 { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule type-parameter-constraints

		// delegate function (callback) prototype associated with syntax rule type-parameter-constraints
		public delegate bool type_parameter_constraints_Callback (SyntaxTreeCallbackReason reason, type_parameter_constraints.production_kind kind, type_parameter_constraints p_type_parameter_constraints);

		// event associated with syntax rule type-parameter-constraints
		public event type_parameter_constraints_Callback type_parameter_constraints_Event;

		// event trigger associated with syntax rule type-parameter-constraints
		public bool Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason reason, type_parameter_constraints.production_kind kind, type_parameter_constraints p_type_parameter_constraints)
		{
			bool? status = type_parameter_constraints_Event?.Invoke (reason, kind, p_type_parameter_constraints);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule type-parameter-constraints
		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints
		//

		public void Traverse (type_parameter_constraints p_type_parameter_constraints)
		{
			if (p_type_parameter_constraints.isLocked())
				return;
			p_type_parameter_constraints.dolock();
			type_parameter_constraints.production_kind kind = (type_parameter_constraints.production_kind) p_type_parameter_constraints.kind;
			p_type_parameter_constraints.turn_reset ();
			if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_type_parameter_constraints))
			switch (kind)
			{
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_1:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint

					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_primary_constraint);
					p_type_parameter_constraints.turn_inc ();
					Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_2:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: secondary-constraints

					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_secondary_constraints);
					p_type_parameter_constraints.turn_inc ();
					Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_3:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: constructor-constraint

					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_constructor_constraint);
					p_type_parameter_constraints.turn_inc ();
					Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_4:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' secondary-constraints

					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_primary_constraint);
					p_type_parameter_constraints.turn_inc ();
					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_secondary_constraints);
					p_type_parameter_constraints.turn_inc ();
					Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_5:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' constructor-constraint

					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_primary_constraint);
					p_type_parameter_constraints.turn_inc ();
					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_constructor_constraint);
					p_type_parameter_constraints.turn_inc ();
					Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_6:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: secondary-constraints ',' constructor-constraint

					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_secondary_constraints);
					p_type_parameter_constraints.turn_inc ();
					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_constructor_constraint);
					p_type_parameter_constraints.turn_inc ();
					Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_7:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' secondary-constraints ',' constructor-constraint

					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_primary_constraint);
					p_type_parameter_constraints.turn_inc ();
					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_secondary_constraints);
					p_type_parameter_constraints.turn_inc ();
					if (Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints))
						Traverse (p_type_parameter_constraints.m_constructor_constraint);
					p_type_parameter_constraints.turn_inc ();
					Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_type_parameter_constraints);
				break;
			}
			Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_type_parameter_constraints);
			p_type_parameter_constraints.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule type-parameter-constraints
		//

		public void TraverseCommon (type_parameter_constraints p_type_parameter_constraints)
		{
			type_parameter_constraints.production_kind kind = (type_parameter_constraints.production_kind) p_type_parameter_constraints.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_type_parameter_constraints))
			switch (kind)
			{
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_1:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint

						TraverseCommon (p_type_parameter_constraints.m_primary_constraint);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_2:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: secondary-constraints

						TraverseCommon (p_type_parameter_constraints.m_secondary_constraints);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_3:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: constructor-constraint

						TraverseCommon (p_type_parameter_constraints.m_constructor_constraint);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_4:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' secondary-constraints

						TraverseCommon (p_type_parameter_constraints.m_primary_constraint);
						TraverseCommon (p_type_parameter_constraints.m_comma);
						TraverseCommon (p_type_parameter_constraints.m_secondary_constraints);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_5:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' constructor-constraint

						TraverseCommon (p_type_parameter_constraints.m_primary_constraint);
						TraverseCommon (p_type_parameter_constraints.m_comma);
						TraverseCommon (p_type_parameter_constraints.m_constructor_constraint);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_6:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: secondary-constraints ',' constructor-constraint

						TraverseCommon (p_type_parameter_constraints.m_secondary_constraints);
						TraverseCommon (p_type_parameter_constraints.m_comma);
						TraverseCommon (p_type_parameter_constraints.m_constructor_constraint);
				break;
				case type_parameter_constraints.production_kind.g_type_parameter_constraints_7:
					// traverse syntax tree node associated with production
					// type-parameter-constraints: primary-constraint ',' secondary-constraints ',' constructor-constraint

						TraverseCommon (p_type_parameter_constraints.m_primary_constraint);
						TraverseCommon (p_type_parameter_constraints.m_comma);
						TraverseCommon (p_type_parameter_constraints.m_secondary_constraints);
						TraverseCommon (p_type_parameter_constraints.m_comma_1);
						TraverseCommon (p_type_parameter_constraints.m_constructor_constraint);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_type_parameter_constraints);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule type-parameter-constraints

		//
		// create syntax tree node associated with production
		// type-parameter-constraints: primary-constraint

		//

		public type_parameter_constraints type_parameter_constraints_1 (primary_constraint p_primary_constraint)
		{
			type_parameter_constraints p_type_parameter_constraints_ref = new type_parameter_constraints(p_primary_constraint);
			p_primary_constraint.parent = p_type_parameter_constraints_ref;
			Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints.production_kind.g_type_parameter_constraints_1, p_type_parameter_constraints_ref);
			return p_type_parameter_constraints_ref;
		}

		//
		// create syntax tree node associated with production
		// type-parameter-constraints: secondary-constraints

		//

		public type_parameter_constraints type_parameter_constraints_2 (secondary_constraints p_secondary_constraints)
		{
			type_parameter_constraints p_type_parameter_constraints_ref = new type_parameter_constraints(p_secondary_constraints);
			p_secondary_constraints.parent = p_type_parameter_constraints_ref;
			Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints.production_kind.g_type_parameter_constraints_2, p_type_parameter_constraints_ref);
			return p_type_parameter_constraints_ref;
		}

		//
		// create syntax tree node associated with production
		// type-parameter-constraints: constructor-constraint

		//

		public type_parameter_constraints type_parameter_constraints_3 (constructor_constraint p_constructor_constraint)
		{
			type_parameter_constraints p_type_parameter_constraints_ref = new type_parameter_constraints(p_constructor_constraint);
			p_constructor_constraint.parent = p_type_parameter_constraints_ref;
			Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints.production_kind.g_type_parameter_constraints_3, p_type_parameter_constraints_ref);
			return p_type_parameter_constraints_ref;
		}

		//
		// create syntax tree node associated with production
		// type-parameter-constraints: primary-constraint ',' secondary-constraints

		//

		public type_parameter_constraints type_parameter_constraints_4 (primary_constraint p_primary_constraint, SyntaxTreeToken p_token, secondary_constraints p_secondary_constraints)
		{
			type_parameter_constraints p_type_parameter_constraints_ref = new type_parameter_constraints(p_primary_constraint, p_token, p_secondary_constraints);
			p_primary_constraint.parent = p_type_parameter_constraints_ref;
			p_token.parent = p_type_parameter_constraints_ref;
			p_secondary_constraints.parent = p_type_parameter_constraints_ref;
			Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints.production_kind.g_type_parameter_constraints_4, p_type_parameter_constraints_ref);
			return p_type_parameter_constraints_ref;
		}

		//
		// create syntax tree node associated with production
		// type-parameter-constraints: primary-constraint ',' constructor-constraint

		//

		public type_parameter_constraints type_parameter_constraints_5 (primary_constraint p_primary_constraint, SyntaxTreeToken p_token, constructor_constraint p_constructor_constraint)
		{
			type_parameter_constraints p_type_parameter_constraints_ref = new type_parameter_constraints(p_primary_constraint, p_token, p_constructor_constraint);
			p_primary_constraint.parent = p_type_parameter_constraints_ref;
			p_token.parent = p_type_parameter_constraints_ref;
			p_constructor_constraint.parent = p_type_parameter_constraints_ref;
			Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints.production_kind.g_type_parameter_constraints_5, p_type_parameter_constraints_ref);
			return p_type_parameter_constraints_ref;
		}

		//
		// create syntax tree node associated with production
		// type-parameter-constraints: secondary-constraints ',' constructor-constraint

		//

		public type_parameter_constraints type_parameter_constraints_6 (secondary_constraints p_secondary_constraints, SyntaxTreeToken p_token, constructor_constraint p_constructor_constraint)
		{
			type_parameter_constraints p_type_parameter_constraints_ref = new type_parameter_constraints(p_secondary_constraints, p_token, p_constructor_constraint);
			p_secondary_constraints.parent = p_type_parameter_constraints_ref;
			p_token.parent = p_type_parameter_constraints_ref;
			p_constructor_constraint.parent = p_type_parameter_constraints_ref;
			Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints.production_kind.g_type_parameter_constraints_6, p_type_parameter_constraints_ref);
			return p_type_parameter_constraints_ref;
		}

		//
		// create syntax tree node associated with production
		// type-parameter-constraints: primary-constraint ',' secondary-constraints ',' constructor-constraint

		//

		public type_parameter_constraints type_parameter_constraints_7 (primary_constraint p_primary_constraint, SyntaxTreeToken p_token, secondary_constraints p_secondary_constraints, SyntaxTreeToken p_token_1, constructor_constraint p_constructor_constraint)
		{
			type_parameter_constraints p_type_parameter_constraints_ref = new type_parameter_constraints(p_primary_constraint, p_token, p_secondary_constraints, p_token_1, p_constructor_constraint);
			p_primary_constraint.parent = p_type_parameter_constraints_ref;
			p_token.parent = p_type_parameter_constraints_ref;
			p_secondary_constraints.parent = p_type_parameter_constraints_ref;
			p_token_1.parent = p_type_parameter_constraints_ref;
			p_constructor_constraint.parent = p_type_parameter_constraints_ref;
			Raise_type_parameter_constraints_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, type_parameter_constraints.production_kind.g_type_parameter_constraints_7, p_type_parameter_constraints_ref);
			return p_type_parameter_constraints_ref;
		}
		#endregion
	};
}
