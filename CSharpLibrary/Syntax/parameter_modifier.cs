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
	// class associated with syntax rule parameter-modifier
	//

	[DataContract]
	public class	parameter_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule parameter-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule parameter-modifier
		{
			g_parameter_modifier_1 = 1,	// parameter-mode-modifier

			g_parameter_modifier_2 = 2,	// this

		};
		#endregion
		#region production markers associated with the syntax rule parameter-modifier

		// markers associated with production: parameter-modifier -> parameter-mode-modifier

		public enum production_marker_1 : ushort
		{
			m_parameter_mode_modifier,
			final
		};

		// markers associated with production: parameter-modifier -> this

		public enum production_marker_2 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule parameter-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule parameter-modifier

		//
		// Constructor associated with the following production(s)
		// parameter-modifier -> parameter-mode-modifier

		//

		public parameter_modifier (parameter_mode_modifier p_parameter_mode_modifier) : base ((uint) ProductionID._parameter_modifier_ID, (uint) production_kind.g_parameter_modifier_1)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_parameter_mode_modifier = p_parameter_mode_modifier;
		}

		//
		// Constructor associated with the following production(s)
		// parameter-modifier -> this

		//

		public parameter_modifier (SyntaxTreeToken p_token) : base ((uint) ProductionID._parameter_modifier_ID, (uint) production_kind.g_parameter_modifier_2)
		{
			++g_counter;
			_init ();
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children[0] = m_this = p_token;
		}

		public parameter_modifier () { }

		// Copy constructor

		public parameter_modifier (parameter_modifier p_parameter_modifier) : base (p_parameter_modifier.id, p_parameter_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_parameter_modifier.appInfo;
			switch ((production_kind) p_parameter_modifier.kind)
			{
				case production_kind.g_parameter_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_parameter_mode_modifier = (p_parameter_modifier.m_parameter_mode_modifier != null) ? new parameter_mode_modifier (p_parameter_modifier.m_parameter_mode_modifier) : null) != null) m_parameter_mode_modifier.parent = this;
					break;
				case production_kind.g_parameter_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_this = (p_parameter_modifier.m_this != null) ? new SyntaxTreeToken (p_parameter_modifier.m_this) : null) != null) m_this.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "parameter_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new parameter_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_parameter_mode_modifier?.Dispose ();
			m_this?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule parameter-modifier

		// Content changing function(s) associated with production(s) of syntax rule parameter-modifier

		//
		// Content changing function associated with following production(s)
		// parameter-modifier -> parameter-mode-modifier

		//

		public void change(parameter_mode_modifier p_parameter_mode_modifier)
		{
			_init ();
			this.kind = (uint) production_kind.g_parameter_modifier_1;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_parameter_mode_modifier = p_parameter_mode_modifier;
			reparent (parent);
		}

		//
		// Content changing function associated with following production(s)
		// parameter-modifier -> this

		//

		public void change(SyntaxTreeToken p_token)
		{
			_init ();
			this.kind = (uint) production_kind.g_parameter_modifier_2;
			children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
			children [0] = m_this = p_token;
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule parameter-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_parameter_mode_modifier != null) && m_parameter_mode_modifier.checkInclusion (element) ||
				(m_this != null) && m_this.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule parameter-modifier

		//
		// emit production tree node associated with any production of syntax rule parameter-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_parameter_modifier_1:
					// emit syntax tree node associated with production
					// parameter-modifier: parameter-mode-modifier

					s += m_parameter_mode_modifier.Emit (depth - 1);
				break;
				case production_kind.g_parameter_modifier_2:
					// emit syntax tree node associated with production
					// parameter-modifier: this

					s += m_this.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule parameter-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "parameter_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_parameter_modifier_1:
					// emit syntax tree node associated with production
					// parameter-modifier: parameter-mode-modifier

					s += m_parameter_mode_modifier.EmitProductionTree (depth - 1);
				break;
				case production_kind.g_parameter_modifier_2:
					// emit syntax tree node associated with production
					// parameter-modifier: this

					s += "this";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule parameter-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule parameter-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			parameter_modifier.production_kind kind = (parameter_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case parameter_modifier.production_kind.g_parameter_modifier_1:
					// traverse syntax tree node associated with production
					// parameter-modifier: parameter-mode-modifier

						m_parameter_mode_modifier.Visit (visitor, appData);
				break;
				case parameter_modifier.production_kind.g_parameter_modifier_2:
					// traverse syntax tree node associated with production
					// parameter-modifier: this

						m_this.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_parameter_mode_modifier?.reparent (this);
			m_this?.reparent (this);
		}

		//
		// initialize object associated with syntax rule parameter-modifier
		//

		public void _init ()
		{
			m_parameter_mode_modifier = null;
			m_this = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule parameter-modifier

		// counter of all nodes associated with syntax rule parameter-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule parameter-modifier
		[DataMember (Name = "m_parameter_mode_modifier")] public parameter_mode_modifier m_parameter_mode_modifier { get; private set; }
		[DataMember (Name = "m_this")] public SyntaxTreeToken m_this { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule parameter-modifier

		// delegate function (callback) prototype associated with syntax rule parameter-modifier
		public delegate bool parameter_modifier_Callback (SyntaxTreeCallbackReason reason, parameter_modifier.production_kind kind, parameter_modifier p_parameter_modifier);

		// event associated with syntax rule parameter-modifier
		public event parameter_modifier_Callback parameter_modifier_Event;

		// event trigger associated with syntax rule parameter-modifier
		public bool Raise_parameter_modifier_Event (SyntaxTreeCallbackReason reason, parameter_modifier.production_kind kind, parameter_modifier p_parameter_modifier)
		{
			bool? status = parameter_modifier_Event?.Invoke (reason, kind, p_parameter_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule parameter-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule parameter-modifier
		//

		public void Traverse (parameter_modifier p_parameter_modifier)
		{
			if (p_parameter_modifier.isLocked())
				return;
			p_parameter_modifier.dolock();
			parameter_modifier.production_kind kind = (parameter_modifier.production_kind) p_parameter_modifier.kind;
			p_parameter_modifier.turn_reset ();
			if (Raise_parameter_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_parameter_modifier))
			switch (kind)
			{
				case parameter_modifier.production_kind.g_parameter_modifier_1:
					// traverse syntax tree node associated with production
					// parameter-modifier: parameter-mode-modifier

					if (Raise_parameter_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_parameter_modifier))
						Traverse (p_parameter_modifier.m_parameter_mode_modifier);
					p_parameter_modifier.turn_inc ();
					Raise_parameter_modifier_Event (SyntaxTreeCallbackReason.TraversalMidTermCallbackReason, kind, p_parameter_modifier);
				break;
				case parameter_modifier.production_kind.g_parameter_modifier_2:
					// traverse syntax tree node associated with production
					// parameter-modifier: this

				break;
			}
			Raise_parameter_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_parameter_modifier);
			p_parameter_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule parameter-modifier
		//

		public void TraverseCommon (parameter_modifier p_parameter_modifier)
		{
			parameter_modifier.production_kind kind = (parameter_modifier.production_kind) p_parameter_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_parameter_modifier))
			switch (kind)
			{
				case parameter_modifier.production_kind.g_parameter_modifier_1:
					// traverse syntax tree node associated with production
					// parameter-modifier: parameter-mode-modifier

						TraverseCommon (p_parameter_modifier.m_parameter_mode_modifier);
				break;
				case parameter_modifier.production_kind.g_parameter_modifier_2:
					// traverse syntax tree node associated with production
					// parameter-modifier: this

						TraverseCommon (p_parameter_modifier.m_this);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_parameter_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule parameter-modifier

		//
		// create syntax tree node associated with production
		// parameter-modifier: parameter-mode-modifier

		//

		public parameter_modifier parameter_modifier_1 (parameter_mode_modifier p_parameter_mode_modifier)
		{
			parameter_modifier p_parameter_modifier_ref = new parameter_modifier(p_parameter_mode_modifier);
			p_parameter_mode_modifier.parent = p_parameter_modifier_ref;
			Raise_parameter_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, parameter_modifier.production_kind.g_parameter_modifier_1, p_parameter_modifier_ref);
			return p_parameter_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// parameter-modifier: this

		//

		public parameter_modifier parameter_modifier_2 (SyntaxTreeToken p_token)
		{
			parameter_modifier p_parameter_modifier_ref = new parameter_modifier(p_token);
			p_token.parent = p_parameter_modifier_ref;
			Raise_parameter_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, parameter_modifier.production_kind.g_parameter_modifier_2, p_parameter_modifier_ref);
			return p_parameter_modifier_ref;
		}
		#endregion
	};
}
