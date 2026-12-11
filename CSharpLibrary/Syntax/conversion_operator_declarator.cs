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
	// class associated with syntax rule conversion-operator-declarator
	//

	[DataContract]
	public class	conversion_operator_declarator : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule conversion-operator-declarator
		public enum production_kind : ushort	// enumerated production(s) of syntax rule conversion-operator-declarator
		{
			g_conversion_operator_declarator_1 = 1,	// implicit operator type '(' fixed-parameter ')'

			g_conversion_operator_declarator_2 = 2,	// explicit operator type '(' fixed-parameter ')'

		};
		#endregion
		#region production markers associated with the syntax rule conversion-operator-declarator

		// markers associated with production: conversion-operator-declarator -> implicit operator type '(' fixed-parameter ')'

		public enum production_marker_1 : ushort
		{
			m_type,
			m_fixed_parameter,
			final
		};

		// markers associated with production: conversion-operator-declarator -> explicit operator type '(' fixed-parameter ')'

		public enum production_marker_2 : ushort
		{
			m_type,
			m_fixed_parameter,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule conversion-operator-declarator

		// Constructor declaration(s) associated with production(s) of syntax rule conversion-operator-declarator

		//
		// Constructor associated with the following production(s)
		// conversion-operator-declarator -> implicit operator type '(' fixed-parameter ')'

		// conversion-operator-declarator -> explicit operator type '(' fixed-parameter ')'

		//

		public conversion_operator_declarator (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, type p_type, SyntaxTreeToken p_token_2, fixed_parameter p_fixed_parameter, SyntaxTreeToken p_token_3, int kind) : base ((uint) ProductionID._conversion_operator_declarator_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_conversion_operator_declarator_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
				children[0] = m_implicit = p_token;
				children[1] = m_operator = p_token_1;
				children[2] = m_type = p_type;
				children[3] = m_lrb = p_token_2;
				children[4] = m_fixed_parameter = p_fixed_parameter;
				children[5] = m_rrb = p_token_3;
				break;
			case production_kind.g_conversion_operator_declarator_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
				children[0] = m_explicit = p_token;
				children[1] = m_operator = p_token_1;
				children[2] = m_type = p_type;
				children[3] = m_lrb = p_token_2;
				children[4] = m_fixed_parameter = p_fixed_parameter;
				children[5] = m_rrb = p_token_3;
				break;
			default:
				{
					string[] args = new string[] { "conversion_operator_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public conversion_operator_declarator () { }

		// Copy constructor

		public conversion_operator_declarator (conversion_operator_declarator p_conversion_operator_declarator) : base (p_conversion_operator_declarator.id, p_conversion_operator_declarator.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_conversion_operator_declarator.appInfo;
			switch ((production_kind) p_conversion_operator_declarator.kind)
			{
				case production_kind.g_conversion_operator_declarator_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_implicit = (p_conversion_operator_declarator.m_implicit != null) ? new SyntaxTreeToken (p_conversion_operator_declarator.m_implicit) : null) != null) m_implicit.parent = this;
					if ((children [1] = m_operator = (p_conversion_operator_declarator.m_operator != null) ? new SyntaxTreeToken (p_conversion_operator_declarator.m_operator) : null) != null) m_operator.parent = this;
					if ((children [2] = m_type = (p_conversion_operator_declarator.m_type != null) ? new type (p_conversion_operator_declarator.m_type) : null) != null) m_type.parent = this;
					if ((children [3] = m_lrb = (p_conversion_operator_declarator.m_lrb != null) ? new SyntaxTreeToken (p_conversion_operator_declarator.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [4] = m_fixed_parameter = (p_conversion_operator_declarator.m_fixed_parameter != null) ? new fixed_parameter (p_conversion_operator_declarator.m_fixed_parameter) : null) != null) m_fixed_parameter.parent = this;
					if ((children [5] = m_rrb = (p_conversion_operator_declarator.m_rrb != null) ? new SyntaxTreeToken (p_conversion_operator_declarator.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				case production_kind.g_conversion_operator_declarator_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
					if ((children [0] = m_explicit = (p_conversion_operator_declarator.m_explicit != null) ? new SyntaxTreeToken (p_conversion_operator_declarator.m_explicit) : null) != null) m_explicit.parent = this;
					if ((children [1] = m_operator = (p_conversion_operator_declarator.m_operator != null) ? new SyntaxTreeToken (p_conversion_operator_declarator.m_operator) : null) != null) m_operator.parent = this;
					if ((children [2] = m_type = (p_conversion_operator_declarator.m_type != null) ? new type (p_conversion_operator_declarator.m_type) : null) != null) m_type.parent = this;
					if ((children [3] = m_lrb = (p_conversion_operator_declarator.m_lrb != null) ? new SyntaxTreeToken (p_conversion_operator_declarator.m_lrb) : null) != null) m_lrb.parent = this;
					if ((children [4] = m_fixed_parameter = (p_conversion_operator_declarator.m_fixed_parameter != null) ? new fixed_parameter (p_conversion_operator_declarator.m_fixed_parameter) : null) != null) m_fixed_parameter.parent = this;
					if ((children [5] = m_rrb = (p_conversion_operator_declarator.m_rrb != null) ? new SyntaxTreeToken (p_conversion_operator_declarator.m_rrb) : null) != null) m_rrb.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "conversion_operator_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new conversion_operator_declarator (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_implicit?.Dispose ();
			m_operator?.Dispose ();
			m_type?.Dispose ();
			m_lrb?.Dispose ();
			m_fixed_parameter?.Dispose ();
			m_rrb?.Dispose ();
			m_explicit?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule conversion-operator-declarator

		// Content changing function(s) associated with production(s) of syntax rule conversion-operator-declarator

		//
		// Content changing function associated with following production(s)
		// conversion-operator-declarator -> implicit operator type '(' fixed-parameter ')'

		// conversion-operator-declarator -> explicit operator type '(' fixed-parameter ')'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, type p_type, SyntaxTreeToken p_token_2, fixed_parameter p_fixed_parameter, SyntaxTreeToken p_token_3, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_conversion_operator_declarator_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
				children [0] = m_implicit = p_token;
				children [1] = m_operator = p_token_1;
				children [2] = m_type = p_type;
				children [3] = m_lrb = p_token_2;
				children [4] = m_fixed_parameter = p_fixed_parameter;
				children [5] = m_rrb = p_token_3;
				break;
			case production_kind.g_conversion_operator_declarator_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 6);
				children [0] = m_explicit = p_token;
				children [1] = m_operator = p_token_1;
				children [2] = m_type = p_type;
				children [3] = m_lrb = p_token_2;
				children [4] = m_fixed_parameter = p_fixed_parameter;
				children [5] = m_rrb = p_token_3;
				break;
			default:
				{
					string[] args = new string[] { "conversion_operator_declarator" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule conversion-operator-declarator
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_implicit != null) && m_implicit.checkInclusion (element) ||
				(m_operator != null) && m_operator.checkInclusion (element) ||
				(m_type != null) && m_type.checkInclusion (element) ||
				(m_lrb != null) && m_lrb.checkInclusion (element) ||
				(m_fixed_parameter != null) && m_fixed_parameter.checkInclusion (element) ||
				(m_rrb != null) && m_rrb.checkInclusion (element) ||
				(m_explicit != null) && m_explicit.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule conversion-operator-declarator

		//
		// emit production tree node associated with any production of syntax rule conversion-operator-declarator
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_conversion_operator_declarator_1:
					// emit syntax tree node associated with production
					// conversion-operator-declarator: implicit operator type '(' fixed-parameter ')'

					s += m_implicit.Emit (depth - 1);
					s += " ";
					s += m_operator.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_fixed_parameter.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
				case production_kind.g_conversion_operator_declarator_2:
					// emit syntax tree node associated with production
					// conversion-operator-declarator: explicit operator type '(' fixed-parameter ')'

					s += m_explicit.Emit (depth - 1);
					s += " ";
					s += m_operator.Emit (depth - 1);
					s += " ";
					s += m_type.Emit (depth - 1);
					s += " ";
					s += m_lrb.Emit (depth - 1);
					s += " ";
					s += m_fixed_parameter.Emit (depth - 1);
					s += " ";
					s += m_rrb.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule conversion-operator-declarator
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "conversion_operator_declarator (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_conversion_operator_declarator_1:
					// emit syntax tree node associated with production
					// conversion-operator-declarator: implicit operator type '(' fixed-parameter ')'

					s += "implicit";
					s += ' ';
					s += "operator";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_fixed_parameter.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
				case production_kind.g_conversion_operator_declarator_2:
					// emit syntax tree node associated with production
					// conversion-operator-declarator: explicit operator type '(' fixed-parameter ')'

					s += "explicit";
					s += ' ';
					s += "operator";
					s += ' ';
					s += m_type.EmitProductionTree (depth - 1);
					s += ' ';
					s += "lrb";
					s += ' ';
					s += m_fixed_parameter.EmitProductionTree (depth - 1);
					s += ' ';
					s += "rrb";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule conversion-operator-declarator

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule conversion-operator-declarator with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			conversion_operator_declarator.production_kind kind = (conversion_operator_declarator.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case conversion_operator_declarator.production_kind.g_conversion_operator_declarator_1:
					// traverse syntax tree node associated with production
					// conversion-operator-declarator: implicit operator type '(' fixed-parameter ')'

						m_implicit.Visit (visitor, appData);
						m_operator.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_fixed_parameter.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
				case conversion_operator_declarator.production_kind.g_conversion_operator_declarator_2:
					// traverse syntax tree node associated with production
					// conversion-operator-declarator: explicit operator type '(' fixed-parameter ')'

						m_explicit.Visit (visitor, appData);
						m_operator.Visit (visitor, appData);
						m_type.Visit (visitor, appData);
						m_lrb.Visit (visitor, appData);
						m_fixed_parameter.Visit (visitor, appData);
						m_rrb.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_implicit?.reparent (this);
			m_operator?.reparent (this);
			m_type?.reparent (this);
			m_lrb?.reparent (this);
			m_fixed_parameter?.reparent (this);
			m_rrb?.reparent (this);
			m_explicit?.reparent (this);
		}

		//
		// initialize object associated with syntax rule conversion-operator-declarator
		//

		public void _init ()
		{
			m_implicit = null;
			m_operator = null;
			m_type = null;
			m_lrb = null;
			m_fixed_parameter = null;
			m_rrb = null;
			m_explicit = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule conversion-operator-declarator

		// counter of all nodes associated with syntax rule conversion-operator-declarator
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule conversion-operator-declarator
		[DataMember (Name = "m_implicit")] public SyntaxTreeToken m_implicit { get; private set; }
		[DataMember (Name = "m_operator")] public SyntaxTreeToken m_operator { get; private set; }
		[DataMember (Name = "m_type")] public type m_type { get; private set; }
		[DataMember (Name = "m_lrb")] public SyntaxTreeToken m_lrb { get; private set; }
		[DataMember (Name = "m_fixed_parameter")] public fixed_parameter m_fixed_parameter { get; private set; }
		[DataMember (Name = "m_rrb")] public SyntaxTreeToken m_rrb { get; private set; }
		[DataMember (Name = "m_explicit")] public SyntaxTreeToken m_explicit { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule conversion-operator-declarator

		// delegate function (callback) prototype associated with syntax rule conversion-operator-declarator
		public delegate bool conversion_operator_declarator_Callback (SyntaxTreeCallbackReason reason, conversion_operator_declarator.production_kind kind, conversion_operator_declarator p_conversion_operator_declarator);

		// event associated with syntax rule conversion-operator-declarator
		public event conversion_operator_declarator_Callback conversion_operator_declarator_Event;

		// event trigger associated with syntax rule conversion-operator-declarator
		public bool Raise_conversion_operator_declarator_Event (SyntaxTreeCallbackReason reason, conversion_operator_declarator.production_kind kind, conversion_operator_declarator p_conversion_operator_declarator)
		{
			bool? status = conversion_operator_declarator_Event?.Invoke (reason, kind, p_conversion_operator_declarator);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule conversion-operator-declarator
		//
		// traverse syntax tree node associated with any production of syntax rule conversion-operator-declarator
		//

		public void Traverse (conversion_operator_declarator p_conversion_operator_declarator)
		{
			if (p_conversion_operator_declarator.isLocked())
				return;
			p_conversion_operator_declarator.dolock();
			conversion_operator_declarator.production_kind kind = (conversion_operator_declarator.production_kind) p_conversion_operator_declarator.kind;
			p_conversion_operator_declarator.turn_reset ();
			if (Raise_conversion_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_conversion_operator_declarator))
			switch (kind)
			{
				case conversion_operator_declarator.production_kind.g_conversion_operator_declarator_1:
					// traverse syntax tree node associated with production
					// conversion-operator-declarator: implicit operator type '(' fixed-parameter ')'

					if (Raise_conversion_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conversion_operator_declarator))
						Traverse (p_conversion_operator_declarator.m_type);
					p_conversion_operator_declarator.turn_inc ();
					if (Raise_conversion_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conversion_operator_declarator))
						Traverse (p_conversion_operator_declarator.m_fixed_parameter);
					p_conversion_operator_declarator.turn_inc ();
					Raise_conversion_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conversion_operator_declarator);
				break;
				case conversion_operator_declarator.production_kind.g_conversion_operator_declarator_2:
					// traverse syntax tree node associated with production
					// conversion-operator-declarator: explicit operator type '(' fixed-parameter ')'

					if (Raise_conversion_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conversion_operator_declarator))
						Traverse (p_conversion_operator_declarator.m_type);
					p_conversion_operator_declarator.turn_inc ();
					if (Raise_conversion_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conversion_operator_declarator))
						Traverse (p_conversion_operator_declarator.m_fixed_parameter);
					p_conversion_operator_declarator.turn_inc ();
					Raise_conversion_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_conversion_operator_declarator);
				break;
			}
			Raise_conversion_operator_declarator_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_conversion_operator_declarator);
			p_conversion_operator_declarator.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule conversion-operator-declarator
		//

		public void TraverseCommon (conversion_operator_declarator p_conversion_operator_declarator)
		{
			conversion_operator_declarator.production_kind kind = (conversion_operator_declarator.production_kind) p_conversion_operator_declarator.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_conversion_operator_declarator))
			switch (kind)
			{
				case conversion_operator_declarator.production_kind.g_conversion_operator_declarator_1:
					// traverse syntax tree node associated with production
					// conversion-operator-declarator: implicit operator type '(' fixed-parameter ')'

						TraverseCommon (p_conversion_operator_declarator.m_implicit);
						TraverseCommon (p_conversion_operator_declarator.m_operator);
						TraverseCommon (p_conversion_operator_declarator.m_type);
						TraverseCommon (p_conversion_operator_declarator.m_lrb);
						TraverseCommon (p_conversion_operator_declarator.m_fixed_parameter);
						TraverseCommon (p_conversion_operator_declarator.m_rrb);
				break;
				case conversion_operator_declarator.production_kind.g_conversion_operator_declarator_2:
					// traverse syntax tree node associated with production
					// conversion-operator-declarator: explicit operator type '(' fixed-parameter ')'

						TraverseCommon (p_conversion_operator_declarator.m_explicit);
						TraverseCommon (p_conversion_operator_declarator.m_operator);
						TraverseCommon (p_conversion_operator_declarator.m_type);
						TraverseCommon (p_conversion_operator_declarator.m_lrb);
						TraverseCommon (p_conversion_operator_declarator.m_fixed_parameter);
						TraverseCommon (p_conversion_operator_declarator.m_rrb);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_conversion_operator_declarator);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule conversion-operator-declarator

		//
		// create syntax tree node associated with production
		// conversion-operator-declarator: implicit operator type '(' fixed-parameter ')'

		//

		public conversion_operator_declarator conversion_operator_declarator_1 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, type p_type, SyntaxTreeToken p_token_2, fixed_parameter p_fixed_parameter, SyntaxTreeToken p_token_3)
		{
			conversion_operator_declarator p_conversion_operator_declarator_ref = new conversion_operator_declarator(p_token, p_token_1, p_type, p_token_2, p_fixed_parameter, p_token_3, 1);
			p_token.parent = p_conversion_operator_declarator_ref;
			p_token_1.parent = p_conversion_operator_declarator_ref;
			p_type.parent = p_conversion_operator_declarator_ref;
			p_token_2.parent = p_conversion_operator_declarator_ref;
			p_fixed_parameter.parent = p_conversion_operator_declarator_ref;
			p_token_3.parent = p_conversion_operator_declarator_ref;
			Raise_conversion_operator_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conversion_operator_declarator.production_kind.g_conversion_operator_declarator_1, p_conversion_operator_declarator_ref);
			return p_conversion_operator_declarator_ref;
		}

		//
		// create syntax tree node associated with production
		// conversion-operator-declarator: explicit operator type '(' fixed-parameter ')'

		//

		public conversion_operator_declarator conversion_operator_declarator_2 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1, type p_type, SyntaxTreeToken p_token_2, fixed_parameter p_fixed_parameter, SyntaxTreeToken p_token_3)
		{
			conversion_operator_declarator p_conversion_operator_declarator_ref = new conversion_operator_declarator(p_token, p_token_1, p_type, p_token_2, p_fixed_parameter, p_token_3, 2);
			p_token.parent = p_conversion_operator_declarator_ref;
			p_token_1.parent = p_conversion_operator_declarator_ref;
			p_type.parent = p_conversion_operator_declarator_ref;
			p_token_2.parent = p_conversion_operator_declarator_ref;
			p_fixed_parameter.parent = p_conversion_operator_declarator_ref;
			p_token_3.parent = p_conversion_operator_declarator_ref;
			Raise_conversion_operator_declarator_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, conversion_operator_declarator.production_kind.g_conversion_operator_declarator_2, p_conversion_operator_declarator_ref);
			return p_conversion_operator_declarator_ref;
		}
		#endregion
	};
}
