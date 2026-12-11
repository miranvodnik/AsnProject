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
	// class associated with syntax rule switch-label
	//

	[DataContract]
	public class	switch_label : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule switch-label
		public enum production_kind : ushort	// enumerated production(s) of syntax rule switch-label
		{
			g_switch_label_1 = 1,	// case pattern case-guard-optional ':'

			g_switch_label_2 = 2,	// default ':'

		};
		#endregion
		#region production markers associated with the syntax rule switch-label

		// markers associated with production: switch-label -> case pattern case-guard-optional ':'

		public enum production_marker_1 : ushort
		{
			m_pattern,
			m_case_guard_optional,
			final
		};

		// markers associated with production: switch-label -> default ':'

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule switch-label

		// Constructor declaration(s) associated with production(s) of syntax rule switch-label

		//
		// Constructor associated with the following production(s)
		// switch-label -> case pattern case-guard-optional ':'

		//

		public switch_label (SyntaxTreeToken p_token, pattern p_pattern, case_guard_optional p_case_guard_optional, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._switch_label_ID, (uint) production_kind.g_switch_label_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children[0] = m_case = p_token;
			children[1] = m_pattern = p_pattern;
			children[2] = m_case_guard_optional = p_case_guard_optional;
			children[3] = m_colon = p_token_1;
		}

		//
		// Constructor associated with the following production(s)
		// switch-label -> default ':'

		//

		public switch_label (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1) : base ((uint) ProductionID._switch_label_ID, (uint) production_kind.g_switch_label_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_default = p_token;
			children[1] = m_colon = p_token_1;
		}

		public switch_label () { }

		// Copy constructor

		public switch_label (switch_label p_switch_label) : base (p_switch_label.id, p_switch_label.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_switch_label.appInfo;
			switch ((production_kind) p_switch_label.kind)
			{
				case production_kind.g_switch_label_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
					if ((children [0] = m_case = (p_switch_label.m_case != null) ? new SyntaxTreeToken (p_switch_label.m_case) : null) != null) m_case.parent = this;
					if ((children [1] = m_pattern = (p_switch_label.m_pattern != null) ? new pattern (p_switch_label.m_pattern) : null) != null) m_pattern.parent = this;
					if ((children [2] = m_case_guard_optional = (p_switch_label.m_case_guard_optional != null) ? new case_guard_optional (p_switch_label.m_case_guard_optional) : null) != null) m_case_guard_optional.parent = this;
					if ((children [3] = m_colon = (p_switch_label.m_colon != null) ? new SyntaxTreeToken (p_switch_label.m_colon) : null) != null) m_colon.parent = this;
					break;
				case production_kind.g_switch_label_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_default = (p_switch_label.m_default != null) ? new SyntaxTreeToken (p_switch_label.m_default) : null) != null) m_default.parent = this;
					if ((children [1] = m_colon = (p_switch_label.m_colon != null) ? new SyntaxTreeToken (p_switch_label.m_colon) : null) != null) m_colon.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "switch_label" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new switch_label (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_case?.Dispose ();
			m_pattern?.Dispose ();
			m_case_guard_optional?.Dispose ();
			m_colon?.Dispose ();
			m_default?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule switch-label

		// Content changing function(s) associated with production(s) of syntax rule switch-label

		//
		// Content changing function associated with following production(s)
		// switch-label -> case pattern case-guard-optional ':'

		//

		public void change(SyntaxTreeToken p_token, pattern p_pattern, case_guard_optional p_case_guard_optional, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_switch_label_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 4);
			children [0] = m_case = p_token;
			children [1] = m_pattern = p_pattern;
			children [2] = m_case_guard_optional = p_case_guard_optional;
			children [3] = m_colon = p_token_1;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// switch-label -> default ':'

		//

		public void change(SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			_init ();
			this.kind = (uint) production_kind.g_switch_label_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_default = p_token;
			children [1] = m_colon = p_token_1;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule switch-label
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_case != null) && m_case.checkInclusion (element) ||
				(m_pattern != null) && m_pattern.checkInclusion (element) ||
				(m_case_guard_optional != null) && m_case_guard_optional.checkInclusion (element) ||
				(m_colon != null) && m_colon.checkInclusion (element) ||
				(m_default != null) && m_default.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule switch-label

		//
		// emit production tree node associated with any production of syntax rule switch-label
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_switch_label_1:
					// emit syntax tree node associated with production
					// switch-label: case pattern case-guard-optional ':'

					s += m_case.Emit (depth - 1);
					s += " ";
					s += m_pattern.Emit (depth - 1);
					s += " ";
					s += m_case_guard_optional.Emit (depth - 1);
					s += " ";
					s += m_colon.Emit (depth - 1);
				break;
				case production_kind.g_switch_label_2:
					// emit syntax tree node associated with production
					// switch-label: default ':'

					s += m_default.Emit (depth - 1);
					s += " ";
					s += m_colon.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule switch-label
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "switch_label (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_switch_label_1:
					// emit syntax tree node associated with production
					// switch-label: case pattern case-guard-optional ':'

					s += "case";
					s += ' ';
					s += m_pattern.EmitProductionTree (depth - 1);
					s += ' ';
					s += m_case_guard_optional.EmitProductionTree (depth - 1);
					s += ' ';
					s += "colon";
				break;
				case production_kind.g_switch_label_2:
					// emit syntax tree node associated with production
					// switch-label: default ':'

					s += "default";
					s += ' ';
					s += "colon";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule switch-label

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule switch-label with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			switch_label.production_kind kind = (switch_label.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case switch_label.production_kind.g_switch_label_1:
					// traverse syntax tree node associated with production
					// switch-label: case pattern case-guard-optional ':'

						m_case.Visit (visitor, appData);
						m_pattern.Visit (visitor, appData);
						m_case_guard_optional.Visit (visitor, appData);
						m_colon.Visit (visitor, appData);
				break;
				case switch_label.production_kind.g_switch_label_2:
					// traverse syntax tree node associated with production
					// switch-label: default ':'

						m_default.Visit (visitor, appData);
						m_colon.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_case?.reparent (this);
			m_pattern?.reparent (this);
			m_case_guard_optional?.reparent (this);
			m_colon?.reparent (this);
			m_default?.reparent (this);
		}

		//
		// initialize object associated with syntax rule switch-label
		//

		public void _init ()
		{
			m_case = null;
			m_pattern = null;
			m_case_guard_optional = null;
			m_colon = null;
			m_default = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule switch-label

		// counter of all nodes associated with syntax rule switch-label
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule switch-label
		[DataMember (Name = "m_case")] public SyntaxTreeToken m_case { get; private set; }
		[DataMember (Name = "m_pattern")] public pattern m_pattern { get; private set; }
		[DataMember (Name = "m_case_guard_optional")] public case_guard_optional m_case_guard_optional { get; private set; }
		[DataMember (Name = "m_colon")] public SyntaxTreeToken m_colon { get; private set; }
		[DataMember (Name = "m_default")] public SyntaxTreeToken m_default { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule switch-label

		// delegate function (callback) prototype associated with syntax rule switch-label
		public delegate bool switch_label_Callback (SyntaxTreeCallbackReason reason, switch_label.production_kind kind, switch_label p_switch_label);

		// event associated with syntax rule switch-label
		public event switch_label_Callback switch_label_Event;

		// event trigger associated with syntax rule switch-label
		public bool Raise_switch_label_Event (SyntaxTreeCallbackReason reason, switch_label.production_kind kind, switch_label p_switch_label)
		{
			bool? status = switch_label_Event?.Invoke (reason, kind, p_switch_label);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule switch-label
		//
		// traverse syntax tree node associated with any production of syntax rule switch-label
		//

		public void Traverse (switch_label p_switch_label)
		{
			if (p_switch_label.isLocked())
				return;
			p_switch_label.dolock();
			switch_label.production_kind kind = (switch_label.production_kind) p_switch_label.kind;
			p_switch_label.turn_reset ();
			if (Raise_switch_label_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_switch_label))
			switch (kind)
			{
				case switch_label.production_kind.g_switch_label_1:
					// traverse syntax tree node associated with production
					// switch-label: case pattern case-guard-optional ':'

					if (Raise_switch_label_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_label))
						Traverse (p_switch_label.m_pattern);
					p_switch_label.turn_inc ();
					if (Raise_switch_label_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_label))
						Traverse (p_switch_label.m_case_guard_optional);
					p_switch_label.turn_inc ();
					Raise_switch_label_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_switch_label);
				break;
				case switch_label.production_kind.g_switch_label_2:
					// traverse syntax tree node associated with production
					// switch-label: default ':'

				break;
			}
			Raise_switch_label_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_switch_label);
			p_switch_label.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule switch-label
		//

		public void TraverseCommon (switch_label p_switch_label)
		{
			switch_label.production_kind kind = (switch_label.production_kind) p_switch_label.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_switch_label))
			switch (kind)
			{
				case switch_label.production_kind.g_switch_label_1:
					// traverse syntax tree node associated with production
					// switch-label: case pattern case-guard-optional ':'

						TraverseCommon (p_switch_label.m_case);
						TraverseCommon (p_switch_label.m_pattern);
						TraverseCommon (p_switch_label.m_case_guard_optional);
						TraverseCommon (p_switch_label.m_colon);
				break;
				case switch_label.production_kind.g_switch_label_2:
					// traverse syntax tree node associated with production
					// switch-label: default ':'

						TraverseCommon (p_switch_label.m_default);
						TraverseCommon (p_switch_label.m_colon);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_switch_label);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule switch-label

		//
		// create syntax tree node associated with production
		// switch-label: case pattern case-guard-optional ':'

		//

		public switch_label switch_label_1 (SyntaxTreeToken p_token, pattern p_pattern, case_guard_optional p_case_guard_optional, SyntaxTreeToken p_token_1)
		{
			switch_label p_switch_label_ref = new switch_label(p_token, p_pattern, p_case_guard_optional, p_token_1);
			p_token.parent = p_switch_label_ref;
			p_pattern.parent = p_switch_label_ref;
			p_case_guard_optional.parent = p_switch_label_ref;
			p_token_1.parent = p_switch_label_ref;
			Raise_switch_label_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, switch_label.production_kind.g_switch_label_1, p_switch_label_ref);
			return p_switch_label_ref;
		}

		//
		// create syntax tree node associated with production
		// switch-label: default ':'

		//

		public switch_label switch_label_2 (SyntaxTreeToken p_token, SyntaxTreeToken p_token_1)
		{
			switch_label p_switch_label_ref = new switch_label(p_token, p_token_1);
			p_token.parent = p_switch_label_ref;
			p_token_1.parent = p_switch_label_ref;
			Raise_switch_label_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, switch_label.production_kind.g_switch_label_2, p_switch_label_ref);
			return p_switch_label_ref;
		}
		#endregion
	};
}
