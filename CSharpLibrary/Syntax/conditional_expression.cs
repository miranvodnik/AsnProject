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
	// class associated with syntax rule conditional-expression
	//

	[DataContract]
	public class	conditional_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule conditional-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule conditional-expression
		{
			g_conditional_expression_1 = 1,	// null-coalescing-expression

			g_conditional_expression_2 = 2,	// null-coalescing-expression '?' expression ':' expression

			g_conditional_expression_3 = 3,	// null-coalescing-expression '?' ref variable-reference ':' ref variable-reference

		};
		#endregion
		#region production markers associated with the syntax rule conditional-expression

		// markers associated with production: conditional-expression -> null-coalescing-expression

		public enum production_marker_1 : ushort
		{
			m_null_coalescing_expression,
			final
		};

		// markers associated with production: conditional-expression -> null-coalescing-expression '?' expression ':' expression

		public enum production_marker_2 : ushort
		{
			m_null_coalescing_expression,
			m_expression,
			m_expression_1,
			final
		};

		// markers associated with production: conditional-expression -> null-coalescing-expression '?' ref variable-reference ':' ref variable-reference

		public enum production_marker_3 : ushort
		{
			m_null_coalescing_expression,
			m_variable_reference,
			m_variable_reference_1,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule conditional-expression

		// Constructor declaration(s) associated with production(s) of syntax rule conditional-expression

		//
		// Constructor associated with the following production(s)
		// conditional-expression -> null-coalescing-expression

		//

		public conditional_expression (null_coalescing_expression p_null_coalescing_expression) : base ((uint) ProductionID._conditional_expression_ID, (uint) production_kind.g_conditional_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_null_coalescing_expression = p_null_coalescing_expression;
		}

		//
		// Constructor associated with the following production(s)
		// conditional-expression -> null-coalescing-expression '?' expression ':' expression

		//

		public conditional_expression (null_coalescing_expression p_null_coalescing_expression, SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1, expression p_expression_1) : base ((uint) ProductionID._conditional_expression_ID, (uint) production_kind.g_conditional_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children[0] = m_null_coalescing_expression = p_null_coalescing_expression;
			children[1] = m_aif_op = p_token;
			children[2] = m_expression = p_expression;
			children[3] = m_colon = p_token_1;
			children[4] = m_expression_1 = p_expression_1;
		}

		//
		// Constructor associated with the following production(s)
		// conditional-expression -> null-coalescing-expression '?' ref variable-reference ':' ref variable-reference

		//

		public conditional_expression (null_coalescing_expression p_null_coalescing_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, variable_reference p_variable_reference, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3, variable_reference p_variable_reference_1) : base ((uint) ProductionID._conditional_expression_ID, (uint) production_kind.g_conditional_expression_3)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children[0] = m_null_coalescing_expression = p_null_coalescing_expression;
			children[1] = m_aif_op = p_token;
			children[2] = m_ref = p_token_1;
			children[3] = m_variable_reference = p_variable_reference;
			children[4] = m_colon = p_token_2;
			children[5] = m_ref_1 = p_token_3;
			children[6] = m_variable_reference_1 = p_variable_reference_1;
		}

		public conditional_expression () { }

		// Copy constructor

		public conditional_expression (conditional_expression p_conditional_expression) : base (p_conditional_expression.id, p_conditional_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_conditional_expression.appInfo;
			switch ((production_kind) p_conditional_expression.kind)
			{
				case production_kind.g_conditional_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_null_coalescing_expression = (p_conditional_expression.m_null_coalescing_expression != null) ? new null_coalescing_expression (p_conditional_expression.m_null_coalescing_expression) : null) != null) m_null_coalescing_expression.parent = this;
					break;
				case production_kind.g_conditional_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
					if ((children [0] = m_null_coalescing_expression = (p_conditional_expression.m_null_coalescing_expression != null) ? new null_coalescing_expression (p_conditional_expression.m_null_coalescing_expression) : null) != null) m_null_coalescing_expression.parent = this;
					if ((children [1] = m_aif_op = (p_conditional_expression.m_aif_op != null) ? new SyntaxTreeToken (p_conditional_expression.m_aif_op) : null) != null) m_aif_op.parent = this;
					if ((children [2] = m_expression = (p_conditional_expression.m_expression != null) ? new expression (p_conditional_expression.m_expression) : null) != null) m_expression.parent = this;
					if ((children [3] = m_colon = (p_conditional_expression.m_colon != null) ? new SyntaxTreeToken (p_conditional_expression.m_colon) : null) != null) m_colon.parent = this;
					if ((children [4] = m_expression_1 = (p_conditional_expression.m_expression_1 != null) ? new expression (p_conditional_expression.m_expression_1) : null) != null) m_expression_1.parent = this;
					break;
				case production_kind.g_conditional_expression_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
					if ((children [0] = m_null_coalescing_expression = (p_conditional_expression.m_null_coalescing_expression != null) ? new null_coalescing_expression (p_conditional_expression.m_null_coalescing_expression) : null) != null) m_null_coalescing_expression.parent = this;
					if ((children [1] = m_aif_op = (p_conditional_expression.m_aif_op != null) ? new SyntaxTreeToken (p_conditional_expression.m_aif_op) : null) != null) m_aif_op.parent = this;
					if ((children [2] = m_ref = (p_conditional_expression.m_ref != null) ? new SyntaxTreeToken (p_conditional_expression.m_ref) : null) != null) m_ref.parent = this;
					if ((children [3] = m_variable_reference = (p_conditional_expression.m_variable_reference != null) ? new variable_reference (p_conditional_expression.m_variable_reference) : null) != null) m_variable_reference.parent = this;
					if ((children [4] = m_colon = (p_conditional_expression.m_colon != null) ? new SyntaxTreeToken (p_conditional_expression.m_colon) : null) != null) m_colon.parent = this;
					if ((children [5] = m_ref_1 = (p_conditional_expression.m_ref_1 != null) ? new SyntaxTreeToken (p_conditional_expression.m_ref_1) : null) != null) m_ref_1.parent = this;
					if ((children [6] = m_variable_reference_1 = (p_conditional_expression.m_variable_reference_1 != null) ? new variable_reference (p_conditional_expression.m_variable_reference_1) : null) != null) m_variable_reference_1.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "conditional_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new conditional_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_null_coalescing_expression?.Dispose ();
			m_aif_op?.Dispose ();
			m_expression?.Dispose ();
			m_expression_1?.Dispose ();
			m_colon?.Dispose ();
			m_ref?.Dispose ();
			m_ref_1?.Dispose ();
			m_variable_reference?.Dispose ();
			m_variable_reference_1?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule conditional-expression

		// Content changing function(s) associated with production(s) of syntax rule conditional-expression

		//
		// Content changing function associated with following production(s)
		// conditional-expression -> null-coalescing-expression

		//

		public void change(null_coalescing_expression p_null_coalescing_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_conditional_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_null_coalescing_expression = p_null_coalescing_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// conditional-expression -> null-coalescing-expression '?' expression ':' expression

		//

		public void change(null_coalescing_expression p_null_coalescing_expression, SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1, expression p_expression_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_conditional_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 5);
			children [0] = m_null_coalescing_expression = p_null_coalescing_expression;
			children [1] = m_aif_op = p_token;
			children [2] = m_expression = p_expression;
			children [3] = m_colon = p_token_1;
			children [4] = m_expression_1 = p_expression_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// conditional-expression -> null-coalescing-expression '?' ref variable-reference ':' ref variable-reference

		//

		public void change(null_coalescing_expression p_null_coalescing_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, variable_reference p_variable_reference, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3, variable_reference p_variable_reference_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_conditional_expression_3;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 7);
			children [0] = m_null_coalescing_expression = p_null_coalescing_expression;
			children [1] = m_aif_op = p_token;
			children [2] = m_ref = p_token_1;
			children [3] = m_variable_reference = p_variable_reference;
			children [4] = m_colon = p_token_2;
			children [5] = m_ref_1 = p_token_3;
			children [6] = m_variable_reference_1 = p_variable_reference_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule conditional-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_null_coalescing_expression != null) && m_null_coalescing_expression.checkInclusion (element) ||
				(m_aif_op != null) && m_aif_op.checkInclusion (element) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				(m_expression_1 != null) && m_expression_1.checkInclusion (element) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				(m_ref != null) && m_ref.checkInclusion (element) ||
				(m_ref_1 != null) && m_ref_1.checkInclusion (element) ||
				(m_variable_reference != null) && m_variable_reference.checkInclusion (element) ||
				(m_variable_reference_1 != null) && m_variable_reference_1.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule conditional-expression

		//
		// emit production tree node associated with any production of syntax rule conditional-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_conditional_expression_1:
					// emit syntax tree node associated with production
					// conditional-expression: null-coalescing-expression

					s += m_null_coalescing_expression.Emit (depth - 1);
				break;
				case production_kind.g_conditional_expression_2:
					// emit syntax tree node associated with production
					// conditional-expression: null-coalescing-expression '?' expression ':' expression

					s += m_null_coalescing_expression.Emit (depth - 1);
					s += " ";
					s += m_aif_op.Emit (depth - 1);
					s += " ";
					s += m_expression.Emit (depth - 1);
					s += " ";
					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_expression_1.Emit (depth - 1);
				break;
				case production_kind.g_conditional_expression_3:
					// emit syntax tree node associated with production
					// conditional-expression: null-coalescing-expression '?' ref variable-reference ':' ref variable-reference

					s += m_null_coalescing_expression.Emit (depth - 1);
					s += " ";
					s += m_aif_op.Emit (depth - 1);
					s += " ";
					s += m_ref.Emit (depth - 1);
					s += " ";
					s += m_variable_reference.Emit (depth - 1);
					s += " ";
					s += m_colon.Emit (depth - 1);
					s += " ";
					s += m_ref_1.Emit (depth - 1);
					s += " ";
					s += m_variable_reference_1.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule conditional-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "conditional_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_conditional_expression_1:
					// emit syntax tree node associated with production
					// conditional-expression: null-coalescing-expression

					s += m_null_coalescing_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_conditional_expression_2:
					// emit syntax tree node associated with production
					// conditional-expression: null-coalescing-expression '?' expression ':' expression

					s += m_null_coalescing_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "aif_op";
					s += ' ';
					s += m_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "colon";
					s += ' ';
					s += m_expression_1.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_conditional_expression_3:
					// emit syntax tree node associated with production
					// conditional-expression: null-coalescing-expression '?' ref variable-reference ':' ref variable-reference

					s += m_null_coalescing_expression.EmitProductionTree (depth - 1);
					s += ' ';
					s += "aif_op";
					s += ' ';
					s += "ref";
					s += ' ';
					s += m_variable_reference.EmitProductionTree (depth - 1);
					s += ' ';
					s += "colon";
					s += ' ';
					s += "ref";
					s += ' ';
					s += m_variable_reference_1.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule conditional-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule conditional-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			conditional_expression.production_kind kind = (conditional_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case conditional_expression.production_kind.g_conditional_expression_1:
					// traverse syntax tree node associated with production
					// conditional-expression: null-coalescing-expression

						m_null_coalescing_expression.Visit (visitor, appData);
				break;
				case conditional_expression.production_kind.g_conditional_expression_2:
					// traverse syntax tree node associated with production
					// conditional-expression: null-coalescing-expression '?' expression ':' expression

						m_null_coalescing_expression.Visit (visitor, appData);
						m_aif_op.Visit (visitor, appData);
						m_expression.Visit (visitor, appData);
						m_colon.Visit (visitor, appData);
						m_expression_1.Visit (visitor, appData);
				break;
				case conditional_expression.production_kind.g_conditional_expression_3:
					// traverse syntax tree node associated with production
					// conditional-expression: null-coalescing-expression '?' ref variable-reference ':' ref variable-reference

						m_null_coalescing_expression.Visit (visitor, appData);
						m_aif_op.Visit (visitor, appData);
						m_ref.Visit (visitor, appData);
						m_variable_reference.Visit (visitor, appData);
						m_colon.Visit (visitor, appData);
						m_ref_1.Visit (visitor, appData);
						m_variable_reference_1.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_null_coalescing_expression?.reparent (this);
			m_aif_op?.reparent (this);
			m_expression?.reparent (this);
			m_expression_1?.reparent (this);

			m_colon?.reparent (this);
			m_ref?.reparent (this);
			m_ref_1?.reparent (this);

			m_variable_reference?.reparent (this);
			m_variable_reference_1?.reparent (this);

		}

		//
		// initialize object associated with syntax rule conditional-expression
		//

		public void _init ()
		{
			m_null_coalescing_expression = null;
			m_aif_op = null;
			m_expression = null;
			m_expression_1 = null;
			m_colon = null;
			m_ref = null;
			m_ref_1 = null;
			m_variable_reference = null;
			m_variable_reference_1 = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule conditional-expression

		// counter of all nodes associated with syntax rule conditional-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule conditional-expression
		[DataMember (Name = "m_null_coalescing_expression")] public null_coalescing_expression m_null_coalescing_expression { get; private set; }
		[DataMember (Name = "m_aif_op")] public SyntaxTreeToken m_aif_op { get; private set; }
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		[DataMember (Name = "m_expression_1")] public expression m_expression_1 { get; private set; }
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		[DataMember (Name = "m_ref")] public SyntaxTreeToken m_ref { get; private set; }
		[DataMember (Name = "m_ref_1")] public SyntaxTreeToken m_ref_1 { get; private set; }
		[DataMember (Name = "m_variable_reference")] public variable_reference m_variable_reference { get; private set; }
		[DataMember (Name = "m_variable_reference_1")] public variable_reference m_variable_reference_1 { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule conditional-expression

		// delegate function (callback) prototype associated with syntax rule conditional-expression
		public delegate bool conditional_expression_Callback (SyntaxTreeCallbackReason reason, conditional_expression.production_kind kind, conditional_expression p_conditional_expression);

		// event associated with syntax rule conditional-expression
		public event conditional_expression_Callback conditional_expression_Event;

		// event trigger associated with syntax rule conditional-expression
		public bool Raise_conditional_expression_Event (SyntaxTreeCallbackReason reason, conditional_expression.production_kind kind, conditional_expression p_conditional_expression)
		{
			bool? status = conditional_expression_Event?.Invoke (reason, kind, p_conditional_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule conditional-expression
		//
		// traverse syntax tree node associated with any production of syntax rule conditional-expression
		//

		public void Traverse (conditional_expression p_conditional_expression)
		{
			if (p_conditional_expression.isLocked())
				return;
			p_conditional_expression.dolock();
			conditional_expression.production_kind kind = (conditional_expression.production_kind) p_conditional_expression.kind;
			p_conditional_expression.turn_reset ();
			if (Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_conditional_expression))
			switch (kind)
			{
				case conditional_expression.production_kind.g_conditional_expression_1:
					// traverse syntax tree node associated with production
					// conditional-expression: null-coalescing-expression

					if (Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_expression))
						Traverse (p_conditional_expression.m_null_coalescing_expression);
					p_conditional_expression.turn_inc ();
					Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_expression);
				break;
				case conditional_expression.production_kind.g_conditional_expression_2:
					// traverse syntax tree node associated with production
					// conditional-expression: null-coalescing-expression '?' expression ':' expression

					if (Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_expression))
						Traverse (p_conditional_expression.m_null_coalescing_expression);
					p_conditional_expression.turn_inc ();
					if (Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_expression))
						Traverse (p_conditional_expression.m_expression);
					p_conditional_expression.turn_inc ();
					if (Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_expression))
						Traverse (p_conditional_expression.m_expression_1);
					p_conditional_expression.turn_inc ();
					Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_expression);
				break;
				case conditional_expression.production_kind.g_conditional_expression_3:
					// traverse syntax tree node associated with production
					// conditional-expression: null-coalescing-expression '?' ref variable-reference ':' ref variable-reference

					if (Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_expression))
						Traverse (p_conditional_expression.m_null_coalescing_expression);
					p_conditional_expression.turn_inc ();
					if (Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_expression))
						Traverse (p_conditional_expression.m_variable_reference);
					p_conditional_expression.turn_inc ();
					if (Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_expression))
						Traverse (p_conditional_expression.m_variable_reference_1);
					p_conditional_expression.turn_inc ();
					Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conditional_expression);
				break;
			}
			Raise_conditional_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_conditional_expression);
			p_conditional_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule conditional-expression
		//

		public void TraverseCommon (conditional_expression p_conditional_expression)
		{
			conditional_expression.production_kind kind = (conditional_expression.production_kind) p_conditional_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_conditional_expression))
			switch (kind)
			{
				case conditional_expression.production_kind.g_conditional_expression_1:
					// traverse syntax tree node associated with production
					// conditional-expression: null-coalescing-expression

						TraverseCommon (p_conditional_expression.m_null_coalescing_expression);
				break;
				case conditional_expression.production_kind.g_conditional_expression_2:
					// traverse syntax tree node associated with production
					// conditional-expression: null-coalescing-expression '?' expression ':' expression

						TraverseCommon (p_conditional_expression.m_null_coalescing_expression);
						TraverseCommon (p_conditional_expression.m_aif_op);
						TraverseCommon (p_conditional_expression.m_expression);
						TraverseCommon (p_conditional_expression.m_colon);
						TraverseCommon (p_conditional_expression.m_expression_1);
				break;
				case conditional_expression.production_kind.g_conditional_expression_3:
					// traverse syntax tree node associated with production
					// conditional-expression: null-coalescing-expression '?' ref variable-reference ':' ref variable-reference

						TraverseCommon (p_conditional_expression.m_null_coalescing_expression);
						TraverseCommon (p_conditional_expression.m_aif_op);
						TraverseCommon (p_conditional_expression.m_ref);
						TraverseCommon (p_conditional_expression.m_variable_reference);
						TraverseCommon (p_conditional_expression.m_colon);
						TraverseCommon (p_conditional_expression.m_ref_1);
						TraverseCommon (p_conditional_expression.m_variable_reference_1);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_conditional_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule conditional-expression

		//
		// create syntax tree node associated with production
		// conditional-expression: null-coalescing-expression

		//

		public conditional_expression conditional_expression_1 (null_coalescing_expression p_null_coalescing_expression)
		{
			conditional_expression p_conditional_expression_ref = new conditional_expression(p_null_coalescing_expression);
			p_null_coalescing_expression.parent = p_conditional_expression_ref;
			Raise_conditional_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conditional_expression.production_kind.g_conditional_expression_1, p_conditional_expression_ref);
			return p_conditional_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// conditional-expression: null-coalescing-expression '?' expression ':' expression

		//

		public conditional_expression conditional_expression_2 (null_coalescing_expression p_null_coalescing_expression, SyntaxTreeToken p_token, expression p_expression, SyntaxTreeToken p_token_1, expression p_expression_1)
		{
			conditional_expression p_conditional_expression_ref = new conditional_expression(p_null_coalescing_expression, p_token, p_expression, p_token_1, p_expression_1);
			p_null_coalescing_expression.parent = p_conditional_expression_ref;
			p_token.parent = p_conditional_expression_ref;
			p_expression.parent = p_conditional_expression_ref;
			p_token_1.parent = p_conditional_expression_ref;
			p_expression_1.parent = p_conditional_expression_ref;
			Raise_conditional_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conditional_expression.production_kind.g_conditional_expression_2, p_conditional_expression_ref);
			return p_conditional_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// conditional-expression: null-coalescing-expression '?' ref variable-reference ':' ref variable-reference

		//

		public conditional_expression conditional_expression_3 (null_coalescing_expression p_null_coalescing_expression, SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, variable_reference p_variable_reference, SyntaxTreeToken p_token_2, SyntaxTreeToken p_token_3, variable_reference p_variable_reference_1)
		{
			conditional_expression p_conditional_expression_ref = new conditional_expression(p_null_coalescing_expression, p_token, p_token_1, p_variable_reference, p_token_2, p_token_3, p_variable_reference_1);
			p_null_coalescing_expression.parent = p_conditional_expression_ref;
			p_token.parent = p_conditional_expression_ref;
			p_token_1.parent = p_conditional_expression_ref;
			p_variable_reference.parent = p_conditional_expression_ref;
			p_token_2.parent = p_conditional_expression_ref;
			p_token_3.parent = p_conditional_expression_ref;
			p_variable_reference_1.parent = p_conditional_expression_ref;
			Raise_conditional_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conditional_expression.production_kind.g_conditional_expression_3, p_conditional_expression_ref);
			return p_conditional_expression_ref;
		}
		#endregion
	};
}
