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
	// class associated with syntax rule attribute-argument-expression
	//

	[DataContract]
	public class	attribute_argument_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule attribute-argument-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule attribute-argument-expression
		{
			g_attribute_argument_expression_1 = 1,	// expression

		};
		#endregion
		#region production markers associated with the syntax rule attribute-argument-expression

		// markers associated with production: attribute-argument-expression -> expression

		public enum production_marker_1 : ushort
		{
			m_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule attribute-argument-expression

		// Constructor declaration(s) associated with production(s) of syntax rule attribute-argument-expression

		//
		// Constructor associated with the following production(s)
		// attribute-argument-expression -> expression

		//

		public attribute_argument_expression (expression p_expression) : base ((uint) ProductionID._attribute_argument_expression_ID, (uint) production_kind.g_attribute_argument_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_expression = p_expression;
		}

		public attribute_argument_expression () { }

		// Copy constructor

		public attribute_argument_expression (attribute_argument_expression p_attribute_argument_expression) : base (p_attribute_argument_expression.id, p_attribute_argument_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_attribute_argument_expression.appInfo;
			switch ((production_kind) p_attribute_argument_expression.kind)
			{
				case production_kind.g_attribute_argument_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_expression = (p_attribute_argument_expression.m_expression != null) ? new expression (p_attribute_argument_expression.m_expression) : null) != null) m_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "attribute_argument_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new attribute_argument_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule attribute-argument-expression

		// Content changing function(s) associated with production(s) of syntax rule attribute-argument-expression

		//
		// Content changing function associated with following production(s)
		// attribute-argument-expression -> expression

		//

		public void change(expression p_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_attribute_argument_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_expression = p_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule attribute-argument-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_expression != null) && m_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule attribute-argument-expression

		//
		// emit production tree node associated with any production of syntax rule attribute-argument-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_attribute_argument_expression_1:
					// emit syntax tree node associated with production
					// attribute-argument-expression: expression

					s += m_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule attribute-argument-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "attribute_argument_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_attribute_argument_expression_1:
					// emit syntax tree node associated with production
					// attribute-argument-expression: expression

					s += m_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule attribute-argument-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-argument-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			attribute_argument_expression.production_kind kind = (attribute_argument_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case attribute_argument_expression.production_kind.g_attribute_argument_expression_1:
					// traverse syntax tree node associated with production
					// attribute-argument-expression: expression

						m_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule attribute-argument-expression
		//

		public void _init ()
		{
			m_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule attribute-argument-expression

		// counter of all nodes associated with syntax rule attribute-argument-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule attribute-argument-expression
		[DataMember (Name = "m_expression")] public expression m_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule attribute-argument-expression

		// delegate function (callback) prototype associated with syntax rule attribute-argument-expression
		public delegate bool attribute_argument_expression_Callback (SyntaxTreeCallbackReason reason, attribute_argument_expression.production_kind kind, attribute_argument_expression p_attribute_argument_expression);

		// event associated with syntax rule attribute-argument-expression
		public event attribute_argument_expression_Callback attribute_argument_expression_Event;

		// event trigger associated with syntax rule attribute-argument-expression
		public bool Raise_attribute_argument_expression_Event (SyntaxTreeCallbackReason reason, attribute_argument_expression.production_kind kind, attribute_argument_expression p_attribute_argument_expression)
		{
			bool? status = attribute_argument_expression_Event?.Invoke (reason, kind, p_attribute_argument_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule attribute-argument-expression
		//
		// traverse syntax tree node associated with any production of syntax rule attribute-argument-expression
		//

		public void Traverse (attribute_argument_expression p_attribute_argument_expression)
		{
			if (p_attribute_argument_expression.isLocked())
				return;
			p_attribute_argument_expression.dolock();
			attribute_argument_expression.production_kind kind = (attribute_argument_expression.production_kind) p_attribute_argument_expression.kind;
			p_attribute_argument_expression.turn_reset ();
			if (Raise_attribute_argument_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_attribute_argument_expression))
			switch (kind)
			{
				case attribute_argument_expression.production_kind.g_attribute_argument_expression_1:
					// traverse syntax tree node associated with production
					// attribute-argument-expression: expression

					if (Raise_attribute_argument_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_argument_expression))
						Traverse (p_attribute_argument_expression.m_expression);
					p_attribute_argument_expression.turn_inc ();
					Raise_attribute_argument_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_attribute_argument_expression);
				break;
			}
			Raise_attribute_argument_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_attribute_argument_expression);
			p_attribute_argument_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule attribute-argument-expression
		//

		public void TraverseCommon (attribute_argument_expression p_attribute_argument_expression)
		{
			attribute_argument_expression.production_kind kind = (attribute_argument_expression.production_kind) p_attribute_argument_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_attribute_argument_expression))
			switch (kind)
			{
				case attribute_argument_expression.production_kind.g_attribute_argument_expression_1:
					// traverse syntax tree node associated with production
					// attribute-argument-expression: expression

						TraverseCommon (p_attribute_argument_expression.m_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_attribute_argument_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule attribute-argument-expression

		//
		// create syntax tree node associated with production
		// attribute-argument-expression: expression

		//

		public attribute_argument_expression attribute_argument_expression_1 (expression p_expression)
		{
			attribute_argument_expression p_attribute_argument_expression_ref = new attribute_argument_expression(p_expression);
			p_expression.parent = p_attribute_argument_expression_ref;
			Raise_attribute_argument_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, attribute_argument_expression.production_kind.g_attribute_argument_expression_1, p_attribute_argument_expression_ref);
			return p_attribute_argument_expression_ref;
		}
		#endregion
	};
}
