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
	// class associated with syntax rule interpolated-string-expression
	//

	[DataContract]
	public class	interpolated_string_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interpolated-string-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interpolated-string-expression
		{
			g_interpolated_string_expression_1 = 1,	// interpolated-regular-string-expression

			g_interpolated_string_expression_2 = 2,	// interpolated-verbatim-string-expression

		};
		#endregion
		#region production markers associated with the syntax rule interpolated-string-expression

		// markers associated with production: interpolated-string-expression -> interpolated-regular-string-expression

		public enum production_marker_1 : ushort
		{
			m_interpolated_regular_string_expression,
			final
		};

		// markers associated with production: interpolated-string-expression -> interpolated-verbatim-string-expression

		public enum production_marker_2 : ushort
		{
			m_interpolated_verbatim_string_expression,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interpolated-string-expression

		// Constructor declaration(s) associated with production(s) of syntax rule interpolated-string-expression

		//
		// Constructor associated with the following production(s)
		// interpolated-string-expression -> interpolated-regular-string-expression

		//

		public interpolated_string_expression (interpolated_regular_string_expression p_interpolated_regular_string_expression) : base ((uint) ProductionID._interpolated_string_expression_ID, (uint) production_kind.g_interpolated_string_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interpolated_regular_string_expression = p_interpolated_regular_string_expression;
		}

		//
		// Constructor associated with the following production(s)
		// interpolated-string-expression -> interpolated-verbatim-string-expression

		//

		public interpolated_string_expression (interpolated_verbatim_string_expression p_interpolated_verbatim_string_expression) : base ((uint) ProductionID._interpolated_string_expression_ID, (uint) production_kind.g_interpolated_string_expression_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_interpolated_verbatim_string_expression = p_interpolated_verbatim_string_expression;
		}

		public interpolated_string_expression () { }

		// Copy constructor

		public interpolated_string_expression (interpolated_string_expression p_interpolated_string_expression) : base (p_interpolated_string_expression.id, p_interpolated_string_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interpolated_string_expression.appInfo;
			switch ((production_kind) p_interpolated_string_expression.kind)
			{
				case production_kind.g_interpolated_string_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interpolated_regular_string_expression = (p_interpolated_string_expression.m_interpolated_regular_string_expression != null) ? new interpolated_regular_string_expression (p_interpolated_string_expression.m_interpolated_regular_string_expression) : null) != null) m_interpolated_regular_string_expression.parent = this;
					break;
				case production_kind.g_interpolated_string_expression_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_interpolated_verbatim_string_expression = (p_interpolated_string_expression.m_interpolated_verbatim_string_expression != null) ? new interpolated_verbatim_string_expression (p_interpolated_string_expression.m_interpolated_verbatim_string_expression) : null) != null) m_interpolated_verbatim_string_expression.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interpolated_string_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interpolated_string_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_interpolated_regular_string_expression?.Dispose ();
			m_interpolated_verbatim_string_expression?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interpolated-string-expression

		// Content changing function(s) associated with production(s) of syntax rule interpolated-string-expression

		//
		// Content changing function associated with following production(s)
		// interpolated-string-expression -> interpolated-regular-string-expression

		//

		public void change(interpolated_regular_string_expression p_interpolated_regular_string_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_interpolated_string_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interpolated_regular_string_expression = p_interpolated_regular_string_expression;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// interpolated-string-expression -> interpolated-verbatim-string-expression

		//

		public void change(interpolated_verbatim_string_expression p_interpolated_verbatim_string_expression)
		{
			_init ();
			this.kind = (uint) production_kind.g_interpolated_string_expression_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_interpolated_verbatim_string_expression = p_interpolated_verbatim_string_expression;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interpolated-string-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_interpolated_regular_string_expression != null) && m_interpolated_regular_string_expression.checkInclusion (element) ||
				(m_interpolated_verbatim_string_expression != null) && m_interpolated_verbatim_string_expression.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interpolated-string-expression

		//
		// emit production tree node associated with any production of syntax rule interpolated-string-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interpolated_string_expression_1:
					// emit syntax tree node associated with production
					// interpolated-string-expression: interpolated-regular-string-expression

					s += m_interpolated_regular_string_expression.Emit (depth - 1);
				break;
				case production_kind.g_interpolated_string_expression_2:
					// emit syntax tree node associated with production
					// interpolated-string-expression: interpolated-verbatim-string-expression

					s += m_interpolated_verbatim_string_expression.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interpolated-string-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interpolated_string_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interpolated_string_expression_1:
					// emit syntax tree node associated with production
					// interpolated-string-expression: interpolated-regular-string-expression

					s += m_interpolated_regular_string_expression.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_interpolated_string_expression_2:
					// emit syntax tree node associated with production
					// interpolated-string-expression: interpolated-verbatim-string-expression

					s += m_interpolated_verbatim_string_expression.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interpolated-string-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interpolated-string-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interpolated_string_expression.production_kind kind = (interpolated_string_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interpolated_string_expression.production_kind.g_interpolated_string_expression_1:
					// traverse syntax tree node associated with production
					// interpolated-string-expression: interpolated-regular-string-expression

						m_interpolated_regular_string_expression.Visit (visitor, appData);
				break;
				case interpolated_string_expression.production_kind.g_interpolated_string_expression_2:
					// traverse syntax tree node associated with production
					// interpolated-string-expression: interpolated-verbatim-string-expression

						m_interpolated_verbatim_string_expression.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_interpolated_regular_string_expression?.reparent (this);
			m_interpolated_verbatim_string_expression?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interpolated-string-expression
		//

		public void _init ()
		{
			m_interpolated_regular_string_expression = null;
			m_interpolated_verbatim_string_expression = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interpolated-string-expression

		// counter of all nodes associated with syntax rule interpolated-string-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interpolated-string-expression
		[DataMember (Name = "m_interpolated_regular_string_expression")] public interpolated_regular_string_expression m_interpolated_regular_string_expression { get; private set; }
		[DataMember (Name = "m_interpolated_verbatim_string_expression")] public interpolated_verbatim_string_expression m_interpolated_verbatim_string_expression { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interpolated-string-expression

		// delegate function (callback) prototype associated with syntax rule interpolated-string-expression
		public delegate bool interpolated_string_expression_Callback (SyntaxTreeCallbackReason reason, interpolated_string_expression.production_kind kind, interpolated_string_expression p_interpolated_string_expression);

		// event associated with syntax rule interpolated-string-expression
		public event interpolated_string_expression_Callback interpolated_string_expression_Event;

		// event trigger associated with syntax rule interpolated-string-expression
		public bool Raise_interpolated_string_expression_Event (SyntaxTreeCallbackReason reason, interpolated_string_expression.production_kind kind, interpolated_string_expression p_interpolated_string_expression)
		{
			bool? status = interpolated_string_expression_Event?.Invoke (reason, kind, p_interpolated_string_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interpolated-string-expression
		//
		// traverse syntax tree node associated with any production of syntax rule interpolated-string-expression
		//

		public void Traverse (interpolated_string_expression p_interpolated_string_expression)
		{
			if (p_interpolated_string_expression.isLocked())
				return;
			p_interpolated_string_expression.dolock();
			interpolated_string_expression.production_kind kind = (interpolated_string_expression.production_kind) p_interpolated_string_expression.kind;
			p_interpolated_string_expression.turn_reset ();
			if (Raise_interpolated_string_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interpolated_string_expression))
			switch (kind)
			{
				case interpolated_string_expression.production_kind.g_interpolated_string_expression_1:
					// traverse syntax tree node associated with production
					// interpolated-string-expression: interpolated-regular-string-expression

					if (Raise_interpolated_string_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolated_string_expression))
						Traverse (p_interpolated_string_expression.m_interpolated_regular_string_expression);
					p_interpolated_string_expression.turn_inc ();
					Raise_interpolated_string_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolated_string_expression);
				break;
				case interpolated_string_expression.production_kind.g_interpolated_string_expression_2:
					// traverse syntax tree node associated with production
					// interpolated-string-expression: interpolated-verbatim-string-expression

					if (Raise_interpolated_string_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolated_string_expression))
						Traverse (p_interpolated_string_expression.m_interpolated_verbatim_string_expression);
					p_interpolated_string_expression.turn_inc ();
					Raise_interpolated_string_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolated_string_expression);
				break;
			}
			Raise_interpolated_string_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interpolated_string_expression);
			p_interpolated_string_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interpolated-string-expression
		//

		public void TraverseCommon (interpolated_string_expression p_interpolated_string_expression)
		{
			interpolated_string_expression.production_kind kind = (interpolated_string_expression.production_kind) p_interpolated_string_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interpolated_string_expression))
			switch (kind)
			{
				case interpolated_string_expression.production_kind.g_interpolated_string_expression_1:
					// traverse syntax tree node associated with production
					// interpolated-string-expression: interpolated-regular-string-expression

						TraverseCommon (p_interpolated_string_expression.m_interpolated_regular_string_expression);
				break;
				case interpolated_string_expression.production_kind.g_interpolated_string_expression_2:
					// traverse syntax tree node associated with production
					// interpolated-string-expression: interpolated-verbatim-string-expression

						TraverseCommon (p_interpolated_string_expression.m_interpolated_verbatim_string_expression);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interpolated_string_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interpolated-string-expression

		//
		// create syntax tree node associated with production
		// interpolated-string-expression: interpolated-regular-string-expression

		//

		public interpolated_string_expression interpolated_string_expression_1 (interpolated_regular_string_expression p_interpolated_regular_string_expression)
		{
			interpolated_string_expression p_interpolated_string_expression_ref = new interpolated_string_expression(p_interpolated_regular_string_expression);
			p_interpolated_regular_string_expression.parent = p_interpolated_string_expression_ref;
			Raise_interpolated_string_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interpolated_string_expression.production_kind.g_interpolated_string_expression_1, p_interpolated_string_expression_ref);
			return p_interpolated_string_expression_ref;
		}

		//
		// create syntax tree node associated with production
		// interpolated-string-expression: interpolated-verbatim-string-expression

		//

		public interpolated_string_expression interpolated_string_expression_2 (interpolated_verbatim_string_expression p_interpolated_verbatim_string_expression)
		{
			interpolated_string_expression p_interpolated_string_expression_ref = new interpolated_string_expression(p_interpolated_verbatim_string_expression);
			p_interpolated_verbatim_string_expression.parent = p_interpolated_string_expression_ref;
			Raise_interpolated_string_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interpolated_string_expression.production_kind.g_interpolated_string_expression_2, p_interpolated_string_expression_ref);
			return p_interpolated_string_expression_ref;
		}
		#endregion
	};
}
