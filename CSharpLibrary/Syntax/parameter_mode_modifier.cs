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
	// class associated with syntax rule parameter-mode-modifier
	//

	[DataContract]
	public class	parameter_mode_modifier : SyntaxTreeBase
	{
		#region enumerated production(s) of syntax rule parameter-mode-modifier
		public enum production_kind : ushort	// enumerated production(s) of syntax rule parameter-mode-modifier
		{
			g_parameter_mode_modifier_1 = 1,	// ref

			g_parameter_mode_modifier_2 = 2,	// out

			g_parameter_mode_modifier_3 = 3,	// in

		};
		#endregion
		#region production markers associated with the syntax rule parameter-mode-modifier

		// markers associated with production: parameter-mode-modifier -> ref

		public enum production_marker_1 : ushort
		{
			final
		};

		// markers associated with production: parameter-mode-modifier -> out

		public enum production_marker_2 : ushort
		{
			final
		};

		// markers associated with production: parameter-mode-modifier -> in

		public enum production_marker_3 : ushort
		{
			final
		};
		#endregion
		#region Constructors and destructors associated with the syntax rule parameter-mode-modifier

		// Constructor declaration(s) associated with production(s) of syntax rule parameter-mode-modifier

		//
		// Constructor associated with the following production(s)
		// parameter-mode-modifier -> ref

		// parameter-mode-modifier -> out

		// parameter-mode-modifier -> in

		//

		public parameter_mode_modifier (SyntaxTreeToken p_token, int kind) : base ((uint) ProductionID._parameter_mode_modifier_ID, (uint) kind)
		{
			++g_counter;
			_init ();
			switch ((production_kind) this.kind)
			{
			case production_kind.g_parameter_mode_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_ref = p_token;
				break;
			case production_kind.g_parameter_mode_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_out = p_token;
				break;
			case production_kind.g_parameter_mode_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children[0] = m_in = p_token;
				break;
			default:
				{
					string[] args = new string[] { "parameter_mode_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		public parameter_mode_modifier () { }

		// Copy constructor

		public parameter_mode_modifier (parameter_mode_modifier p_parameter_mode_modifier) : base (p_parameter_mode_modifier.id, p_parameter_mode_modifier.kind)
		{
			++g_counter;
			_init ();
			appInfo = p_parameter_mode_modifier.appInfo;
			switch ((production_kind) p_parameter_mode_modifier.kind)
			{
				case production_kind.g_parameter_mode_modifier_1:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_ref = (p_parameter_mode_modifier.m_ref != null) ? new SyntaxTreeToken (p_parameter_mode_modifier.m_ref) : null) != null) m_ref.parent = this;
					break;
				case production_kind.g_parameter_mode_modifier_2:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_out = (p_parameter_mode_modifier.m_out != null) ? new SyntaxTreeToken (p_parameter_mode_modifier.m_out) : null) != null) m_out.parent = this;
					break;
				case production_kind.g_parameter_mode_modifier_3:
					children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
					if ((children [0] = m_in = (p_parameter_mode_modifier.m_in != null) ? new SyntaxTreeToken (p_parameter_mode_modifier.m_in) : null) != null) m_in.parent = this;
					break;
				default:
				{
					string[] args = new string[] { "parameter_mode_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
		}

		// Clone node - wrapper of copy constructor

		public override SyntaxTreeBase Clone () { return (SyntaxTreeBase) new parameter_mode_modifier (this); }

		// Destructor

		public new void Dispose ()
		{
			base.Dispose ();
			--g_counter;

			m_ref?.Dispose ();
			m_out?.Dispose ();
			m_in?.Dispose ();

			_init ();
		}
		#endregion
		#region Content changing and inclusion checking methods associated with the syntax rule parameter-mode-modifier

		// Content changing function(s) associated with production(s) of syntax rule parameter-mode-modifier

		//
		// Content changing function associated with following production(s)
		// parameter-mode-modifier -> ref

		// parameter-mode-modifier -> out

		// parameter-mode-modifier -> in

		//

		public void change(SyntaxTreeToken p_token, int kind)
		{
			_init ();
			this.kind = (uint) kind;
			switch ((production_kind) this.kind)
			{
			case production_kind.g_parameter_mode_modifier_1:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_ref = p_token;
				break;
			case production_kind.g_parameter_mode_modifier_2:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_out = p_token;
				break;
			case production_kind.g_parameter_mode_modifier_3:
				children = (SyntaxTreeBase []) Array.CreateInstance (typeof (SyntaxTreeBase), 1);
				children [0] = m_in = p_token;
				break;
			default:
				{
					string[] args = new string[] { "parameter_mode_modifier" };
					throw new SyntaxTreeError (SyntaxTreeError.InvalidKindError, args);
				}
			}
			reparent (parent);
		}

		//
		// check if node 'element' is included within syntax tree associated with syntax rule parameter-mode-modifier
		//

		public new bool checkInclusion (SyntaxTreeBase element)
		{
			return
				(element == this) ||
				(m_ref != null) && m_ref.checkInclusion (element) ||
				(m_out != null) && m_out.checkInclusion (element) ||
				(m_in != null) && m_in.checkInclusion (element) ||
				false;
		}
		#endregion
		#region Syntax tree emit methods associated with the syntax rule parameter-mode-modifier

		//
		// emit production tree node associated with any production of syntax rule parameter-mode-modifier
		//

		public override string Emit (int depth)
		{
			string s = "";
			if (depth != 0)
			switch ((production_kind) kind)
			{
				case production_kind.g_parameter_mode_modifier_1:
					// emit syntax tree node associated with production
					// parameter-mode-modifier: ref

					s += m_ref.Emit (depth - 1);
				break;
				case production_kind.g_parameter_mode_modifier_2:
					// emit syntax tree node associated with production
					// parameter-mode-modifier: out

					s += m_out.Emit (depth - 1);
				break;
				case production_kind.g_parameter_mode_modifier_3:
					// emit syntax tree node associated with production
					// parameter-mode-modifier: in

					s += m_in.Emit (depth - 1);
				break;
			}
			return s.Trim ();
		}

		//
		// emit production tree node associated with any production of syntax rule parameter-mode-modifier
		//

		public override string EmitProductionTree (int depth)
		{
			string s = "parameter_mode_modifier (";
			if (depth != 0)
				switch ((production_kind) kind)
				{
				case production_kind.g_parameter_mode_modifier_1:
					// emit syntax tree node associated with production
					// parameter-mode-modifier: ref

					s += "ref";
				break;
				case production_kind.g_parameter_mode_modifier_2:
					// emit syntax tree node associated with production
					// parameter-mode-modifier: out

					s += "out";
				break;
				case production_kind.g_parameter_mode_modifier_3:
					// emit syntax tree node associated with production
					// parameter-mode-modifier: in

					s += "in";
				break;
			}
			s += ")";
			return s;
		}
		#endregion
		#region Syntax tree traversal,  reperrent, init and iterator methods associated with the syntax rule parameter-mode-modifier

		//
		// traverse sub-tree rooted in this node using selected syntax tree walker
		//

		public override void InvokeTraverse (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).Traverse (this);
		public override void InvokeTraverseCommon (SyntaxTreeWalkerCore syntaxTreeWalker) => ((SyntaxTreeWalker) syntaxTreeWalker).TraverseCommon (this);

		//
		// traverse syntax tree node associated with any production of syntax rule parameter-mode-modifier with specified delegate
		//

		public override void Visit (Func<SyntaxTreeCallbackReason, int, SyntaxTreeBase, object, bool> visitor, object appData)
		{
			parameter_mode_modifier.production_kind kind = (parameter_mode_modifier.production_kind) this.kind;
			if (visitor (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, this, appData))
			switch (kind)
			{
				case parameter_mode_modifier.production_kind.g_parameter_mode_modifier_1:
					// traverse syntax tree node associated with production
					// parameter-mode-modifier: ref

						m_ref.Visit (visitor, appData);
				break;
				case parameter_mode_modifier.production_kind.g_parameter_mode_modifier_2:
					// traverse syntax tree node associated with production
					// parameter-mode-modifier: out

						m_out.Visit (visitor, appData);
				break;
				case parameter_mode_modifier.production_kind.g_parameter_mode_modifier_3:
					// traverse syntax tree node associated with production
					// parameter-mode-modifier: in

						m_in.Visit (visitor, appData);
				break;
			}
			visitor (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, this, appData);
		}

		// reparent sub-tree

		public override void reparent (SyntaxTreeBase parent)
		{
			this.parent = parent;

			m_ref?.reparent (this);
			m_out?.reparent (this);
			m_in?.reparent (this);
		}

		//
		// initialize object associated with syntax rule parameter-mode-modifier
		//

		public void _init ()
		{
			m_ref = null;
			m_out = null;
			m_in = null;
		}
		#endregion
		#region Fields and properties associated with the syntax rule parameter-mode-modifier

		// counter of all nodes associated with syntax rule parameter-mode-modifier
		public static int g_counter;

		// objects associated with terminal and non-terminal symbols within production(s) of syntax rule parameter-mode-modifier
		[DataMember (Name = "m_ref")] public SyntaxTreeToken m_ref { get; private set; }
		[DataMember (Name = "m_out")] public SyntaxTreeToken m_out { get; private set; }
		[DataMember (Name = "m_in")] public SyntaxTreeToken m_in { get; private set; }
		#endregion

	};

	public partial class SyntaxTreeWalker
	{
		#region delegates and events associated with the syntax rule parameter-mode-modifier

		// delegate function (callback) prototype associated with syntax rule parameter-mode-modifier
		public delegate bool parameter_mode_modifier_Callback (SyntaxTreeCallbackReason reason, parameter_mode_modifier.production_kind kind, parameter_mode_modifier p_parameter_mode_modifier);

		// event associated with syntax rule parameter-mode-modifier
		public event parameter_mode_modifier_Callback parameter_mode_modifier_Event;

		// event trigger associated with syntax rule parameter-mode-modifier
		public bool Raise_parameter_mode_modifier_Event (SyntaxTreeCallbackReason reason, parameter_mode_modifier.production_kind kind, parameter_mode_modifier p_parameter_mode_modifier)
		{
			bool? status = parameter_mode_modifier_Event?.Invoke (reason, kind, p_parameter_mode_modifier);
			return (status == null) || status.Value;
		}
		#endregion
		#region syntax tree traversal methods associated with the syntax rule parameter-mode-modifier
		//
		// traverse syntax tree node associated with any production of syntax rule parameter-mode-modifier
		//

		public void Traverse (parameter_mode_modifier p_parameter_mode_modifier)
		{
			if (p_parameter_mode_modifier.isLocked())
				return;
			p_parameter_mode_modifier.dolock();
			parameter_mode_modifier.production_kind kind = (parameter_mode_modifier.production_kind) p_parameter_mode_modifier.kind;
			p_parameter_mode_modifier.turn_reset ();
			if (Raise_parameter_mode_modifier_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, kind, p_parameter_mode_modifier))
			switch (kind)
			{
				case parameter_mode_modifier.production_kind.g_parameter_mode_modifier_1:
					// traverse syntax tree node associated with production
					// parameter-mode-modifier: ref

				break;
				case parameter_mode_modifier.production_kind.g_parameter_mode_modifier_2:
					// traverse syntax tree node associated with production
					// parameter-mode-modifier: out

				break;
				case parameter_mode_modifier.production_kind.g_parameter_mode_modifier_3:
					// traverse syntax tree node associated with production
					// parameter-mode-modifier: in

				break;
			}
			Raise_parameter_mode_modifier_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, kind, p_parameter_mode_modifier);
			p_parameter_mode_modifier.unlock();
		}

		//
		// traverse syntax tree node associated with any production of syntax rule parameter-mode-modifier
		//

		public void TraverseCommon (parameter_mode_modifier p_parameter_mode_modifier)
		{
			parameter_mode_modifier.production_kind kind = (parameter_mode_modifier.production_kind) p_parameter_mode_modifier.kind;
			if (Raise_Common_Event (SyntaxTreeCallbackReason.TraversalPrologueCallbackReason, (int) kind, p_parameter_mode_modifier))
			switch (kind)
			{
				case parameter_mode_modifier.production_kind.g_parameter_mode_modifier_1:
					// traverse syntax tree node associated with production
					// parameter-mode-modifier: ref

						TraverseCommon (p_parameter_mode_modifier.m_ref);
				break;
				case parameter_mode_modifier.production_kind.g_parameter_mode_modifier_2:
					// traverse syntax tree node associated with production
					// parameter-mode-modifier: out

						TraverseCommon (p_parameter_mode_modifier.m_out);
				break;
				case parameter_mode_modifier.production_kind.g_parameter_mode_modifier_3:
					// traverse syntax tree node associated with production
					// parameter-mode-modifier: in

						TraverseCommon (p_parameter_mode_modifier.m_in);
				break;
			}
			Raise_Common_Event (SyntaxTreeCallbackReason.TraversalEpilogueCallbackReason, (int) kind, p_parameter_mode_modifier);
		}
	};
		#endregion

	public partial class SyntaxTreeBuilder : SyntaxTreeWalker
	{
		#region syntax tree builder methods associated with the syntax rule parameter-mode-modifier

		//
		// create syntax tree node associated with production
		// parameter-mode-modifier: ref

		//

		public parameter_mode_modifier parameter_mode_modifier_1 (SyntaxTreeToken p_token)
		{
			parameter_mode_modifier p_parameter_mode_modifier_ref = new parameter_mode_modifier(p_token, 1);
			p_token.parent = p_parameter_mode_modifier_ref;
			Raise_parameter_mode_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, parameter_mode_modifier.production_kind.g_parameter_mode_modifier_1, p_parameter_mode_modifier_ref);
			return p_parameter_mode_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// parameter-mode-modifier: out

		//

		public parameter_mode_modifier parameter_mode_modifier_2 (SyntaxTreeToken p_token)
		{
			parameter_mode_modifier p_parameter_mode_modifier_ref = new parameter_mode_modifier(p_token, 2);
			p_token.parent = p_parameter_mode_modifier_ref;
			Raise_parameter_mode_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, parameter_mode_modifier.production_kind.g_parameter_mode_modifier_2, p_parameter_mode_modifier_ref);
			return p_parameter_mode_modifier_ref;
		}

		//
		// create syntax tree node associated with production
		// parameter-mode-modifier: in

		//

		public parameter_mode_modifier parameter_mode_modifier_3 (SyntaxTreeToken p_token)
		{
			parameter_mode_modifier p_parameter_mode_modifier_ref = new parameter_mode_modifier(p_token, 3);
			p_token.parent = p_parameter_mode_modifier_ref;
			Raise_parameter_mode_modifier_Event (SyntaxTreeCallbackReason.BuilderCallbackReason, parameter_mode_modifier.production_kind.g_parameter_mode_modifier_3, p_parameter_mode_modifier_ref);
			return p_parameter_mode_modifier_ref;
		}
		#endregion
	};
}
