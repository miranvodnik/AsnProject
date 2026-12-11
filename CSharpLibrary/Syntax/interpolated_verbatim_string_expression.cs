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
	// class associated with syntax rule interpolated-verbatim-string-expression
	//

	[DataContract]
	public class	interpolated_verbatim_string_expression : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule interpolated-verbatim-string-expression
		public enum production_kind : ushort	// enumerated production(s) of syntax rule interpolated-verbatim-string-expression
		{
			g_interpolated_verbatim_string_expression_1 = 1,	// Interpolated-Verbatim-String-Start Interpolated-Verbatim-String-Mid-optional-set Interpolated-Verbatim-String-End

		};
		#endregion
		#region production markers associated with the syntax rule interpolated-verbatim-string-expression

		// markers associated with production: interpolated-verbatim-string-expression -> Interpolated-Verbatim-String-Start Interpolated-Verbatim-String-Mid-optional-set Interpolated-Verbatim-String-End

		public enum production_marker_1 : ushort
		{
			m_Interpolated_Verbatim_String_Start,
			m_Interpolated_Verbatim_String_Mid_optional_set,
			m_Interpolated_Verbatim_String_End,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule interpolated-verbatim-string-expression

		// Constructor declaration(s) associated with production(s) of syntax rule interpolated-verbatim-string-expression

		//
		// Constructor associated with the following production(s)
		// interpolated-verbatim-string-expression -> Interpolated-Verbatim-String-Start Interpolated-Verbatim-String-Mid-optional-set Interpolated-Verbatim-String-End

		//

		public interpolated_verbatim_string_expression (Interpolated_Verbatim_String_Start p_Interpolated_Verbatim_String_Start, Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set, Interpolated_Verbatim_String_End p_Interpolated_Verbatim_String_End) : base ((uint) ProductionID._interpolated_verbatim_string_expression_ID, (uint) production_kind.g_interpolated_verbatim_string_expression_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children[0] = m_Interpolated_Verbatim_String_Start = p_Interpolated_Verbatim_String_Start;
			children[1] = m_Interpolated_Verbatim_String_Mid_optional_set = p_Interpolated_Verbatim_String_Mid_optional_set;
			children[2] = m_Interpolated_Verbatim_String_End = p_Interpolated_Verbatim_String_End;
		}

		public interpolated_verbatim_string_expression () { }

		// Copy constructor

		public interpolated_verbatim_string_expression (interpolated_verbatim_string_expression p_interpolated_verbatim_string_expression) : base (p_interpolated_verbatim_string_expression.id, p_interpolated_verbatim_string_expression.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_interpolated_verbatim_string_expression.appInfo;
			switch ((production_kind) p_interpolated_verbatim_string_expression.kind)
			{
				case production_kind.g_interpolated_verbatim_string_expression_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
					if ((children [0] = m_Interpolated_Verbatim_String_Start = (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_Start != null) ? new Interpolated_Verbatim_String_Start (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_Start) : null) != null) m_Interpolated_Verbatim_String_Start.parent = this;
					if ((children [1] = m_Interpolated_Verbatim_String_Mid_optional_set = (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_Mid_optional_set != null) ? new Interpolated_Verbatim_String_Mid_optional_set (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_Mid_optional_set) : null) != null) m_Interpolated_Verbatim_String_Mid_optional_set.parent = this;
					if ((children [2] = m_Interpolated_Verbatim_String_End = (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_End != null) ? new Interpolated_Verbatim_String_End (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_End) : null) != null) m_Interpolated_Verbatim_String_End.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "interpolated_verbatim_string_expression" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new interpolated_verbatim_string_expression (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_Interpolated_Verbatim_String_Start?.Dispose ();
			m_Interpolated_Verbatim_String_Mid_optional_set?.Dispose ();
			m_Interpolated_Verbatim_String_End?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule interpolated-verbatim-string-expression

		// Content changing function(s) associated with production(s) of syntax rule interpolated-verbatim-string-expression

		//
		// Content changing function associated with following production(s)
		// interpolated-verbatim-string-expression -> Interpolated-Verbatim-String-Start Interpolated-Verbatim-String-Mid-optional-set Interpolated-Verbatim-String-End

		//

		public void change(Interpolated_Verbatim_String_Start p_Interpolated_Verbatim_String_Start, Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set, Interpolated_Verbatim_String_End p_Interpolated_Verbatim_String_End)
		{
			_init ();
			this.kind = (uint) production_kind.g_interpolated_verbatim_string_expression_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 3);
			children [0] = m_Interpolated_Verbatim_String_Start = p_Interpolated_Verbatim_String_Start;
			children [1] = m_Interpolated_Verbatim_String_Mid_optional_set = p_Interpolated_Verbatim_String_Mid_optional_set;
			children [2] = m_Interpolated_Verbatim_String_End = p_Interpolated_Verbatim_String_End;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule interpolated-verbatim-string-expression
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_Interpolated_Verbatim_String_Start != null) && m_Interpolated_Verbatim_String_Start.checkInclusion (element) ||
				(m_Interpolated_Verbatim_String_Mid_optional_set != null) && m_Interpolated_Verbatim_String_Mid_optional_set.checkInclusion (element) ||
				(m_Interpolated_Verbatim_String_End != null) && m_Interpolated_Verbatim_String_End.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule interpolated-verbatim-string-expression

		//
		// emit production tree node associated with any production of syntax rule interpolated-verbatim-string-expression
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_interpolated_verbatim_string_expression_1:
					// emit syntax tree node associated with production
					// interpolated-verbatim-string-expression: Interpolated-Verbatim-String-Start Interpolated-Verbatim-String-Mid-optional-set Interpolated-Verbatim-String-End

					s += m_Interpolated_Verbatim_String_Start.Emit (depth - 1);
					s += " ";
					s += m_Interpolated_Verbatim_String_Mid_optional_set.Emit (depth - 1);
					s += " ";
					s += m_Interpolated_Verbatim_String_End.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule interpolated-verbatim-string-expression
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "interpolated_verbatim_string_expression (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_interpolated_verbatim_string_expression_1:
					// emit syntax tree node associated with production
					// interpolated-verbatim-string-expression: Interpolated-Verbatim-String-Start Interpolated-Verbatim-String-Mid-optional-set Interpolated-Verbatim-String-End

					s += m_Interpolated_Verbatim_String_Start.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_Interpolated_Verbatim_String_Mid_optional_set.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_Interpolated_Verbatim_String_End.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule interpolated-verbatim-string-expression

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule interpolated-verbatim-string-expression with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			interpolated_verbatim_string_expression.production_kind kind = (interpolated_verbatim_string_expression.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case interpolated_verbatim_string_expression.production_kind.g_interpolated_verbatim_string_expression_1:
					// traverse syntax tree node associated with production
					// interpolated-verbatim-string-expression: Interpolated-Verbatim-String-Start Interpolated-Verbatim-String-Mid-optional-set Interpolated-Verbatim-String-End

						m_Interpolated_Verbatim_String_Start.Visit (visitor, appData);
						m_Interpolated_Verbatim_String_Mid_optional_set.Visit (visitor, appData);
						m_Interpolated_Verbatim_String_End.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_Interpolated_Verbatim_String_Start?.reparent (this);
			m_Interpolated_Verbatim_String_Mid_optional_set?.reparent (this);
			m_Interpolated_Verbatim_String_End?.reparent (this);
		}

		//
		// initialize object associated with syntax rule interpolated-verbatim-string-expression
		//

		public void _init ()
		{
			m_Interpolated_Verbatim_String_Start = null;
			m_Interpolated_Verbatim_String_Mid_optional_set = null;
			m_Interpolated_Verbatim_String_End = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule interpolated-verbatim-string-expression

		// counter of all nodes associated with syntax rule interpolated-verbatim-string-expression
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule interpolated-verbatim-string-expression
		[DataMember (Name = "m_Interpolated_Verbatim_String_Start")] public Interpolated_Verbatim_String_Start m_Interpolated_Verbatim_String_Start { get; private set; }
		[DataMember (Name = "m_Interpolated_Verbatim_String_Mid_optional_set")] public Interpolated_Verbatim_String_Mid_optional_set m_Interpolated_Verbatim_String_Mid_optional_set { get; private set; }
		[DataMember (Name = "m_Interpolated_Verbatim_String_End")] public Interpolated_Verbatim_String_End m_Interpolated_Verbatim_String_End { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule interpolated-verbatim-string-expression

		// delegate function (callback) prototype associated with syntax rule interpolated-verbatim-string-expression
		public delegate bool interpolated_verbatim_string_expression_Callback (SyntaxTreeCallbackReason reason, interpolated_verbatim_string_expression.production_kind kind, interpolated_verbatim_string_expression p_interpolated_verbatim_string_expression);

		// event associated with syntax rule interpolated-verbatim-string-expression
		public event interpolated_verbatim_string_expression_Callback interpolated_verbatim_string_expression_Event;

		// event trigger associated with syntax rule interpolated-verbatim-string-expression
		public bool Raise_interpolated_verbatim_string_expression_Event (SyntaxTreeCallbackReason reason, interpolated_verbatim_string_expression.production_kind kind, interpolated_verbatim_string_expression p_interpolated_verbatim_string_expression)
		{
			bool? status = interpolated_verbatim_string_expression_Event?.Invoke (reason, kind, p_interpolated_verbatim_string_expression);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule interpolated-verbatim-string-expression
		//
		// traverse syntax tree node associated with any production of syntax rule interpolated-verbatim-string-expression
		//

		public void Traverse (interpolated_verbatim_string_expression p_interpolated_verbatim_string_expression)
		{
			if (p_interpolated_verbatim_string_expression.isLocked())
				return;
			p_interpolated_verbatim_string_expression.dolock();
			interpolated_verbatim_string_expression.production_kind kind = (interpolated_verbatim_string_expression.production_kind) p_interpolated_verbatim_string_expression.kind;
			p_interpolated_verbatim_string_expression.turn_reset ();
			if (Raise_interpolated_verbatim_string_expression_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_interpolated_verbatim_string_expression))
			switch (kind)
			{
				case interpolated_verbatim_string_expression.production_kind.g_interpolated_verbatim_string_expression_1:
					// traverse syntax tree node associated with production
					// interpolated-verbatim-string-expression: Interpolated-Verbatim-String-Start Interpolated-Verbatim-String-Mid-optional-set Interpolated-Verbatim-String-End

					if (Raise_interpolated_verbatim_string_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolated_verbatim_string_expression))
						Traverse (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_Start);
					p_interpolated_verbatim_string_expression.turn_inc ();
					if (Raise_interpolated_verbatim_string_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolated_verbatim_string_expression))
						Traverse (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_Mid_optional_set);
					p_interpolated_verbatim_string_expression.turn_inc ();
					if (Raise_interpolated_verbatim_string_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolated_verbatim_string_expression))
						Traverse (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_End);
					p_interpolated_verbatim_string_expression.turn_inc ();
					Raise_interpolated_verbatim_string_expression_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_interpolated_verbatim_string_expression);
				break;
			}
			Raise_interpolated_verbatim_string_expression_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_interpolated_verbatim_string_expression);
			p_interpolated_verbatim_string_expression.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule interpolated-verbatim-string-expression
		//

		public void TraverseCommon (interpolated_verbatim_string_expression p_interpolated_verbatim_string_expression)
		{
			interpolated_verbatim_string_expression.production_kind kind = (interpolated_verbatim_string_expression.production_kind) p_interpolated_verbatim_string_expression.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_interpolated_verbatim_string_expression))
			switch (kind)
			{
				case interpolated_verbatim_string_expression.production_kind.g_interpolated_verbatim_string_expression_1:
					// traverse syntax tree node associated with production
					// interpolated-verbatim-string-expression: Interpolated-Verbatim-String-Start Interpolated-Verbatim-String-Mid-optional-set Interpolated-Verbatim-String-End

						TraverseCommon (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_Start);
						TraverseCommon (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_Mid_optional_set);
						TraverseCommon (p_interpolated_verbatim_string_expression.m_Interpolated_Verbatim_String_End);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_interpolated_verbatim_string_expression);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule interpolated-verbatim-string-expression

		//
		// create syntax tree node associated with production
		// interpolated-verbatim-string-expression: Interpolated-Verbatim-String-Start Interpolated-Verbatim-String-Mid-optional-set Interpolated-Verbatim-String-End

		//

		public interpolated_verbatim_string_expression interpolated_verbatim_string_expression_1 (Interpolated_Verbatim_String_Start p_Interpolated_Verbatim_String_Start, Interpolated_Verbatim_String_Mid_optional_set p_Interpolated_Verbatim_String_Mid_optional_set, Interpolated_Verbatim_String_End p_Interpolated_Verbatim_String_End)
		{
			interpolated_verbatim_string_expression p_interpolated_verbatim_string_expression_ref = new interpolated_verbatim_string_expression(p_Interpolated_Verbatim_String_Start, p_Interpolated_Verbatim_String_Mid_optional_set, p_Interpolated_Verbatim_String_End);
			p_Interpolated_Verbatim_String_Start.parent = p_interpolated_verbatim_string_expression_ref;
			p_Interpolated_Verbatim_String_Mid_optional_set.parent = p_interpolated_verbatim_string_expression_ref;
			p_Interpolated_Verbatim_String_End.parent = p_interpolated_verbatim_string_expression_ref;
			Raise_interpolated_verbatim_string_expression_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, interpolated_verbatim_string_expression.production_kind.g_interpolated_verbatim_string_expression_1, p_interpolated_verbatim_string_expression_ref);
			return p_interpolated_verbatim_string_expression_ref;
		}
		#endregion
	};
}
