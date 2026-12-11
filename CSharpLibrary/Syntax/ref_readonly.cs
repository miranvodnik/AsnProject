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
	// class associated with syntax rule ref-readonly
	//

	[DataContract]
	public class	ref_readonly : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule ref-readonly
		public enum production_kind : ushort	// enumerated production(s) of syntax rule ref-readonly
		{
			g_ref_readonly_1 = 1,	// ref readonly-optional

		};
		#endregion
		#region production markers associated with the syntax rule ref-readonly

		// markers associated with production: ref-readonly -> ref readonly-optional

		public enum production_marker_1 : ushort
		{
			m_readonly_optional,
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule ref-readonly

		// Constructor declaration(s) associated with production(s) of syntax rule ref-readonly

		//
		// Constructor associated with the following production(s)
		// ref-readonly -> ref readonly-optional

		//

		public ref_readonly (SyntaxTreeToken p_token, readonly_optional p_readonly_optional) : base ((uint) ProductionID._ref_readonly_ID, (uint) production_kind.g_ref_readonly_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children[0] = m_ref = p_token;
			children[1] = m_readonly_optional = p_readonly_optional;
		}

		public ref_readonly () { }

		// Copy constructor

		public ref_readonly (ref_readonly p_ref_readonly) : base (p_ref_readonly.id, p_ref_readonly.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_ref_readonly.appInfo;
			switch ((production_kind) p_ref_readonly.kind)
			{
				case production_kind.g_ref_readonly_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
					if ((children [0] = m_ref = (p_ref_readonly.m_ref != null) ? new SyntaxTreeToken (p_ref_readonly.m_ref) : null) != null) m_ref.parent = this;
					if ((children [1] = m_readonly_optional = (p_ref_readonly.m_readonly_optional != null) ? new readonly_optional (p_ref_readonly.m_readonly_optional) : null) != null) m_readonly_optional.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "ref_readonly" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new ref_readonly (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_ref?.Dispose ();
			m_readonly_optional?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule ref-readonly

		// Content changing function(s) associated with production(s) of syntax rule ref-readonly

		//
		// Content changing function associated with following production(s)
		// ref-readonly -> ref readonly-optional

		//

		public void change(SyntaxTreeToken p_token, readonly_optional p_readonly_optional)
		{
			_init ();
			this.kind = (uint) production_kind.g_ref_readonly_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 2);
			children [0] = m_ref = p_token;
			children [1] = m_readonly_optional = p_readonly_optional;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule ref-readonly
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_ref != null) && m_ref.checkInclusion (element) ||
				(m_readonly_optional != null) && m_readonly_optional.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule ref-readonly

		//
		// emit production tree node associated with any production of syntax rule ref-readonly
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_ref_readonly_1:
					// emit syntax tree node associated with production
					// ref-readonly: ref readonly-optional

					s += m_ref.Emit (depth - 1);
					s += " ";
					s += m_readonly_optional.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule ref-readonly
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "ref_readonly (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_ref_readonly_1:
					// emit syntax tree node associated with production
					// ref-readonly: ref readonly-optional

					s += "ref";
					s += ' ';
					s += m_readonly_optional.EmitProductionTree (depth - 1);
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule ref-readonly

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule ref-readonly with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			ref_readonly.production_kind kind = (ref_readonly.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case ref_readonly.production_kind.g_ref_readonly_1:
					// traverse syntax tree node associated with production
					// ref-readonly: ref readonly-optional

						m_ref.Visit (visitor, appData);
						m_readonly_optional.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_ref?.reparent (this);
			m_readonly_optional?.reparent (this);
		}

		//
		// initialize object associated with syntax rule ref-readonly
		//

		public void _init ()
		{
			m_ref = null;
			m_readonly_optional = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule ref-readonly

		// counter of all nodes associated with syntax rule ref-readonly
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule ref-readonly
		[DataMember (Name = "m_ref")] public SyntaxTreeToken m_ref { get; private set; }
		[DataMember (Name = "m_readonly_optional")] public readonly_optional m_readonly_optional { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule ref-readonly

		// delegate function (callback) prototype associated with syntax rule ref-readonly
		public delegate bool ref_readonly_Callback (SyntaxTreeCallbackReason reason, ref_readonly.production_kind kind, ref_readonly p_ref_readonly);

		// event associated with syntax rule ref-readonly
		public event ref_readonly_Callback ref_readonly_Event;

		// event trigger associated with syntax rule ref-readonly
		public bool Raise_ref_readonly_Event (SyntaxTreeCallbackReason reason, ref_readonly.production_kind kind, ref_readonly p_ref_readonly)
		{
			bool? status = ref_readonly_Event?.Invoke (reason, kind, p_ref_readonly);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule ref-readonly
		//
		// traverse syntax tree node associated with any production of syntax rule ref-readonly
		//

		public void Traverse (ref_readonly p_ref_readonly)
		{
			if (p_ref_readonly.isLocked())
				return;
			p_ref_readonly.dolock();
			ref_readonly.production_kind kind = (ref_readonly.production_kind) p_ref_readonly.kind;
			p_ref_readonly.turn_reset ();
			if (Raise_ref_readonly_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_ref_readonly))
			switch (kind)
			{
				case ref_readonly.production_kind.g_ref_readonly_1:
					// traverse syntax tree node associated with production
					// ref-readonly: ref readonly-optional

					if (Raise_ref_readonly_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_ref_readonly))
						Traverse (p_ref_readonly.m_readonly_optional);
					p_ref_readonly.turn_inc ();
					Raise_ref_readonly_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_ref_readonly);
				break;
			}
			Raise_ref_readonly_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_ref_readonly);
			p_ref_readonly.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule ref-readonly
		//

		public void TraverseCommon (ref_readonly p_ref_readonly)
		{
			ref_readonly.production_kind kind = (ref_readonly.production_kind) p_ref_readonly.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_ref_readonly))
			switch (kind)
			{
				case ref_readonly.production_kind.g_ref_readonly_1:
					// traverse syntax tree node associated with production
					// ref-readonly: ref readonly-optional

						TraverseCommon (p_ref_readonly.m_ref);
						TraverseCommon (p_ref_readonly.m_readonly_optional);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_ref_readonly);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule ref-readonly

		//
		// create syntax tree node associated with production
		// ref-readonly: ref readonly-optional

		//

		public ref_readonly ref_readonly_1 (SyntaxTreeToken p_token, readonly_optional p_readonly_optional)
		{
			ref_readonly p_ref_readonly_ref = new ref_readonly(p_token, p_readonly_optional);
			p_token.parent = p_ref_readonly_ref;
			p_readonly_optional.parent = p_ref_readonly_ref;
			Raise_ref_readonly_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, ref_readonly.production_kind.g_ref_readonly_1, p_ref_readonly_ref);
			return p_ref_readonly_ref;
		}
		#endregion
	};
}
